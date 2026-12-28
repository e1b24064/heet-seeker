using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// ライターの火の場所と強さを、窓のシェーダーに伝える。
    /// 火が点いている間は、ガラスに火が映って外が見えない。消すと、外の吹雪が見えてくる。
    /// </summary>
    [RequireComponent(typeof(Lighter))]
    public sealed class FlameReflection : MonoBehaviour
    {
        // xyzが場所、wが強さ
        private static readonly int WindowFlame = Shader.PropertyToID("_WindowFlame");

        [SerializeField, Min(0.01f), Tooltip("点けた時に、映るまでの秒数")] private float _appearSeconds = 0.1f;
        [SerializeField, Min(0.01f), Tooltip("消した後、目が慣れて外が見えるまでの秒数")] private float _fadeSeconds = 1.2f;

        private Lighter _lighter;
        private float _strength;

        private void Awake() => _lighter = GetComponent<Lighter>();

        private void OnDisable() => Shader.SetGlobalVector(WindowFlame, Vector4.zero);

        // 頭と手が動いた後の場所を使う
        private void LateUpdate()
        {
            float seconds = _lighter.IsLit ? _appearSeconds : _fadeSeconds;
            _strength = Mathf.MoveTowards(_strength, _lighter.IsLit ? 1f : 0f, Time.deltaTime / seconds);
            Vector3 position = transform.position;
            Shader.SetGlobalVector(WindowFlame, new Vector4(position.x, position.y, position.z, _strength));
        }
    }
}
