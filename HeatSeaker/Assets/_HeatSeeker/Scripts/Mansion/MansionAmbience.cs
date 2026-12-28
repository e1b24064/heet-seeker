using HeatSeeker.Audio;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 館の音。風を鳴らし続け、時々、周りのどこかで館をきしませる。Playerに付ける。
    /// </summary>
    public sealed class MansionAmbience : MonoBehaviour
    {
        [Header("間隔（秒）。xが最短、yが最長")]
        [SerializeField, Tooltip("館のきしみ")] private Vector2 _creakGap = new Vector2(9f, 28f);
        [SerializeField, Tooltip("遠くの物音。多いと、怖さより慣れが勝つ")] private Vector2 _distantGap = new Vector2(45f, 110f);
        [SerializeField, Tooltip("シャッターのガタつき。ガレージの中だけ")] private Vector2 _shutterGap = new Vector2(5f, 13f);

        [Header("鳴る場所（Playerからの距離。m）")]
        [SerializeField] private Vector2 _creakDistance = new Vector2(3f, 8f);
        [SerializeField] private Vector2 _distantDistance = new Vector2(8f, 13f);

        [SerializeField, Range(0f, 1f), Tooltip("ガレージの中での、館の風の大きさ")] private float _windInGarage = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("割れた窓のそばでの、吹雪の大きさ。ガレージを1とする")] private float _blizzardAtWindow = 0.6f;

        private SoundLoop _wind;
        private SoundLoop _blizzard;
        private SoundLoop _windowWind;
        private RandomInterval _creak;
        private RandomInterval _distant;
        private RandomInterval _shutter;

        private void Awake()
        {
            _wind = CreateWind(SoundNames.MansionWind);
            _blizzard = CreateWind(SoundNames.GarageBlizzard);
            _windowWind = CreateWind(SoundNames.WindowWind);
            _creak = new RandomInterval(_creakGap);
            _distant = new RandomInterval(_distantGap);
            _shutter = new RandomInterval(new Vector2(0.5f, 2f));
        }

        private void Update()
        {
            bool isInGarage = ColdAir.IsFrom(ColdSource.Shutter, transform.position);
            _wind.Level = isInGarage ? _windInGarage : 1f;
            _blizzard.Level = isInGarage ? 1f : MansionWindow.LoudnessAt(transform.position, isBroken: true) * _blizzardAtWindow;
            _windowWind.Level = MansionWindow.LoudnessAt(transform.position, isBroken: false);

            float deltaTime = Time.deltaTime;
            if (_creak.Tick(deltaTime, _creakGap)) PlayAround(SoundNames.HouseCreak, _creakDistance);
            if (_distant.Tick(deltaTime, _distantGap)) PlayAround(SoundNames.DistantNoise, _distantDistance);
            if (isInGarage && _shutter.Tick(deltaTime, _shutterGap)) SoundPlayer.Play(SoundNames.GarageShutter, Random.Range(0.5f, 1f));
        }

        private SoundLoop CreateWind(string soundName)
        {
            SoundLoop wind = SoundPlayer.CreateLoop(soundName, transform);
            wind.FadeIn = 1.2f;
            wind.FadeOut = 1.2f;
            return wind;
        }

        private void PlayAround(string soundName, Vector2 distance)
        {
            Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
            SoundPlayer.PlayAt(soundName, transform.position + direction * Random.Range(distance.x, distance.y), Random.Range(0.6f, 1f));
        }
    }
}
