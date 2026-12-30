using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Fire;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 主人公のたばこ。合図でライターを出して火を点け、その後は、勝手にときどき吸って煙を吐く。
    /// </summary>
    public sealed class Cigarette : MonoBehaviour
    {
        [SerializeField, Tooltip("くわえているたばこ")] private Transform _stick;
        [SerializeField, Tooltip("たばこの先の火")] private Renderer _ember;
        [SerializeField] private Transform _lighter;
        [SerializeField, Tooltip("炎の明かり")] private Light _light;
        [SerializeField] private ParticleSystem _smoke;
        [SerializeField, Tooltip("吸う間隔（秒）")] private Vector2 _gap = new Vector2(9f, 15f);

        private static readonly Color DimEmber = new Color(0.35f, 0.06f, 0.01f);
        private static readonly Color BrightEmber = new Color(1f, 0.42f, 0.1f);

        private Vector3 _stickRest;
        private Vector3 _lighterRest;
        private float _lightRest;
        private Material _emberMaterial;
        private LighterFlame _lighterParts;

        private void Awake()
        {
            _stickRest = _stick.localPosition;
            _lighterRest = _lighter.localPosition;
            _lightRest = _light.intensity;
            // ふたと炎は、ライターの見た目を作り直すと入れ替わるので、シーンに覚えさせずに探す
            _lighterParts = _lighter.GetComponentInChildren<LighterFlame>(true);
            _emberMaterial = _ember.material;
            _emberMaterial.color = DimEmber;
            _ember.gameObject.SetActive(false);
            _stick.gameObject.SetActive(false);
            _lighter.gameObject.SetActive(false);
            ShowFlame(false);
            _light.enabled = false;
        }

        private void OnDestroy() => Destroy(_emberMaterial);

        /// <summary>たばこをくわえて、火を点ける。</summary>
        public void LightUp() => StartCoroutine(Smoke());

        private IEnumerator Smoke()
        {
            _stick.gameObject.SetActive(true);
            _lighter.gameObject.SetActive(true);
            yield return Raise(_stick, _stickRest, 0f, 0.35f);
            SoundPlayer.Play(SoundNames.SmokeLight);
            yield return Raise(_lighter, _lighterRest, 0f, 0.35f);
            yield return SwingLid(0f, 1f);

            ShowFlame(true);
            _light.enabled = true;
            for (float time = 0f; time < 1.25f; time += Time.deltaTime)
            {
                _light.intensity = _lightRest * Mathf.Lerp(0.75f, 1.1f, Mathf.PerlinNoise(Time.time * 11f, 0f));
                _ember.gameObject.SetActive(time > 0.6f);
                _emberMaterial.color = Color.Lerp(DimEmber, BrightEmber, (time - 0.6f) * 2f);
                yield return null;
            }
            ShowFlame(false);
            _light.enabled = false;
            yield return SwingLid(1f, 0f);
            yield return Raise(_lighter, _lighterRest, 1f, 0.3f);
            _lighter.gameObject.SetActive(false);
            yield return Exhale();

            while (true)
            {
                yield return new WaitForSeconds(Random.Range(_gap.x, _gap.y));
                yield return Glow(BrightEmber, 1.1f);
                yield return Exhale();
            }
        }

        private void ShowFlame(bool isVisible)
        {
            if (_lighterParts != null) _lighterParts.ShowFlame(isVisible);
        }

        private IEnumerator SwingLid(float from, float to)
        {
            const float Seconds = 0.15f;
            if (_lighterParts == null) yield break;

            for (float time = 0f; time < Seconds; time += Time.deltaTime)
            {
                _lighterParts.SetLid(Mathf.Lerp(from, to, time / Seconds));
                yield return null;
            }
            _lighterParts.SetLid(to);
        }

        private IEnumerator Exhale()
        {
            yield return Glow(DimEmber, 0.5f);
            SoundPlayer.Play(SoundNames.SmokeExhale);
            for (int i = 0; i < 22; i++)
            {
                _smoke.Emit(1);
                yield return new WaitForSeconds(0.05f);
            }
        }

        private IEnumerator Glow(Color to, float seconds)
        {
            Color from = _emberMaterial.color;
            for (float time = 0f; time < seconds; time += Time.deltaTime)
            {
                _emberMaterial.color = Color.Lerp(from, to, time / seconds);
                yield return null;
            }
            _emberMaterial.color = to;
        }

        // 画面の下から出し入れする
        /// <param name="lowered">初めにどれだけ下げておくか。0なら下から出し、1なら出ている所から下げる</param>
        private static IEnumerator Raise(Transform target, Vector3 rest, float lowered, float seconds)
        {
            Vector3 hidden = rest + Vector3.down * 0.14f;
            for (float time = 0f; time < seconds; time += Time.deltaTime)
            {
                float raised = Mathf.SmoothStep(lowered, 1f - lowered, time / seconds);
                target.localPosition = Vector3.Lerp(hidden, rest, raised);
                yield return null;
            }
            target.localPosition = lowered > 0f ? hidden : rest;
        }
    }
}
