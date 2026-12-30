#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Escape;
using HeatSeeker.Guest;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace HeatSeeker.Development
{
    /// <summary>
    /// 確かめたい場面へ、すぐに行くためのキー。Unityの中だけで動き、ビルドしたゲームには入らない。
    /// どのシーンでも、自分で現れる。
    /// </summary>
    public sealed class TestShortcuts : MonoBehaviour
    {
        private const float ColdPercent = 20f;
        private const float CallDistance = 2.5f;
        private const float NearestCall = 1f;

        // 除雪車の右側に部品を並べ、その外側に立つ。除雪車の幅の半分は約1m
        private const float PartsFromCenter = 1.55f;
        private const float PartsGap = 0.45f;
        private const float PlayerFromCenter = 2.6f;

        // 冷気の範囲の真ん中は、床からこれだけ高い
        private const float ColdAirHeight = 1.5f;

        private static readonly ItemKind[] Parts =
        {
            ItemKind.Battery, ItemKind.GlowPlug, ItemKind.Antifreeze, ItemKind.DriveBelt
        };

        private GUIStyle _style;
        private PlayerCapture _player;
        private PlayerTemperature _temperature;
        private GuestBrain _guest;
        private int _coldPlace = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Appear() => DontDestroyOnLoad(new GameObject("TestShortcuts").AddComponent<TestShortcuts>().gameObject);

        private void Update()
        {
            if (!CanUse()) return;

            Keyboard keys = Keyboard.current;
            if (keys.f1Key.wasPressedThisFrame) GoToGarage();
            if (keys.f2Key.wasPressedThisFrame) _temperature.Change(BodyTemperature.MaxPercent);
            if (keys.f3Key.wasPressedThisFrame) _temperature.Change(ColdPercent - _temperature.Percent);
            if (keys.f4Key.wasPressedThisFrame) ToggleGuest();
            if (keys.f5Key.wasPressedThisFrame) CallGuest();
            if (keys.f6Key.wasPressedThisFrame) GoToColdPlace();
            if (keys.f8Key.wasPressedThisFrame) BringBoosts();
            if (keys.f9Key.wasPressedThisFrame) _temperature.Change(-BodyTemperature.MaxPercent);
        }

        // 死んだ後と、ポーズ中は使わない
        private bool CanUse()
        {
            if (Keyboard.current == null || Time.timeScale <= 0f) return false;

            // 遊び直すとシーンごと作り直されるので、いなくなっていたら探し直す。消しているGuestも見つける
            if (_player == null) _player = FindObjectOfType<PlayerCapture>();
            if (_player == null) return false;
            if (_temperature == null) _temperature = _player.GetComponent<PlayerTemperature>();
            if (_guest == null) _guest = FindObjectOfType<GuestBrain>(true);
            return !_player.IsFrozen;
        }

        // 部品は増やさず、館に置いてある物を持ってくる。もう拾った物は、そのまま持っている
        private void GoToGarage()
        {
            Snowcat snowcat = Snowcat.All.FirstOrDefault();
            if (snowcat == null) return;

            LetGo();
            Transform cat = snowcat.transform;
            IEnumerable<WorldItem> parts = FindObjectsOfType<WorldItem>().Where(item => Parts.Contains(item.Kind));
            float along = -PartsGap * (Parts.Length - 1) / 2f;
            foreach (WorldItem part in parts)
            {
                part.transform.SetParent(null, true);
                part.transform.position = cat.position + cat.right * PartsFromCenter + cat.forward * along;
                along += PartsGap;
            }

            Vector3 place = cat.position + cat.right * PlayerFromCenter;
            if (NavMesh.SamplePosition(place, out NavMeshHit hit, 1f, NavMesh.AllAreas)) place = hit.position;
            MovePlayer(place, Quaternion.LookRotation(-cat.right));
        }

        // 増やさず、館に置いてある物を1つ持ってくる
        private void BringBoosts()
        {
            Bring(ItemKind.HandWarmer, -0.2f);
            Bring(ItemKind.Brandy, 0.2f);
        }

        /// <param name="side">右にずらす距離（m）</param>
        private void Bring(ItemKind kind, float side)
        {
            WorldItem item = FindObjectsOfType<WorldItem>().FirstOrDefault(found => found.Kind == kind);
            if (item == null) return;

            Transform player = _player.transform;
            item.transform.SetParent(null, true);
            item.transform.position = player.position + player.forward * 0.6f + player.right * side;
        }

        // 押すたびに、割れた窓の部屋と廊下を順に回る
        private void GoToColdPlace()
        {
            List<ColdAir> places = ColdAir.All.Where(air => air.Source == ColdSource.Window).ToList();
            if (places.Count == 0) return;

            LetGo();
            _coldPlace = (_coldPlace + 1) % places.Count;
            Vector3 center = places[_coldPlace].transform.position + Vector3.down * ColdAirHeight;
            if (NavMesh.SamplePosition(center, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                MovePlayer(hit.position, _player.transform.rotation);
        }

        private void MovePlayer(Vector3 position, Quaternion rotation)
        {
            // 付けたまま動かすと、CharacterControllerが元の場所へ戻してしまう
            var controller = _player.GetComponent<CharacterController>();
            controller.enabled = false;
            _player.transform.SetPositionAndRotation(position, rotation);
            controller.enabled = true;
        }

        private void ToggleGuest()
        {
            if (_guest == null) return;

            if (_guest.gameObject.activeSelf) Hide();
            else _guest.gameObject.SetActive(true);
        }

        private void CallGuest()
        {
            if (_guest == null || !TryFindPlaceNearPlayer(out Vector3 place)) return;

            Hide();
            Vector3 toPlayer = _player.transform.position - place;
            toPlayer.y = 0f;
            // 付けたまま動かすと、元の場所から歩いて来ようとする
            var agent = _guest.GetComponent<NavMeshAgent>();
            agent.enabled = false;
            _guest.transform.SetPositionAndRotation(place, Quaternion.LookRotation(toPlayer));
            agent.enabled = true;
            _guest.gameObject.SetActive(true);
        }

        // 前が壁なら、横と後ろも調べる。壁の向こうには出さない
        private bool TryFindPlaceNearPlayer(out Vector3 place)
        {
            Transform player = _player.transform;
            place = player.position;
            if (!NavMesh.SamplePosition(player.position, out NavMeshHit start, 1f, NavMesh.AllAreas)) return false;

            float farthest = 0f;
            foreach (Vector3 direction in new[] { player.forward, player.right, -player.right, -player.forward })
            {
                NavMesh.Raycast(start.position, start.position + direction * CallDistance, out NavMeshHit hit, NavMesh.AllAreas);
                float distance = Vector3.Distance(player.position, hit.position);
                if (distance <= farthest) continue;

                farthest = distance;
                place = hit.position;
                if (direction == player.forward && distance > CallDistance * 0.8f) break;
            }
            return farthest >= NearestCall;
        }

        // 捕まったまま場所だけ変わると、離れた所から吸われ続ける
        private void LetGo()
        {
            if (!_player.IsCaught || _guest == null) return;

            Hide();
            _guest.gameObject.SetActive(true);
        }

        private void Hide()
        {
            if (_guest.gameObject.activeSelf) _guest.GetComponent<GuestTension>().Silence();
            _guest.gameObject.SetActive(false);
            // 次に現れた時に、途中だった行動の続きから始めない
            GuestMemory memory = _guest.GetComponent<GuestPerception>().Memory;
            memory.IsGrabbingPlayer = false;
            memory.IsStunned = false;
            memory.ForgetLastKnownPosition();
        }

        private void OnGUI()
        {
            if (_player == null || !DebugOverlay.IsVisible) return;

            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            string guest = _guest != null && !_guest.gameObject.activeSelf ? "Guestを戻す" : "Guestを消す";
            GUI.Label(new Rect(140f, 270f, 1000f, 40f), $"F1 ガレージ　F2 体温100%　F3 体温{ColdPercent:F0}%　F4 {guest}　F5 Guestを呼ぶ　F6 寒い場所　F7 この文字を隠す　F8 カイロを足元に置く　F9 体温0%", _style);
        }
    }
}
#endif
