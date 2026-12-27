using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 裂けた口の奥の喉。捕まえた時だけ見せる。形と動きはシェーダーが作る。
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class GuestThroat : MonoBehaviour
    {
        private const int Around = 40;
        private const int Along = 48;

        private static readonly int EngulfId = Shader.PropertyToID("_Engulf");
        private static readonly int ChokeId = Shader.PropertyToID("_Choke");

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;
        private Mesh _mesh;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
            _properties = new MaterialPropertyBlock();
            _mesh = CreateMesh();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnDestroy() => Destroy(_mesh);

        /// <param name="engulf">口がどれだけ広がって顔を包んでいるか。0〜1</param>
        /// <param name="choke">喉がどれだけ細く暗く締まっているか。0〜1</param>
        public void Show(float engulf, float choke)
        {
            _properties.SetFloat(EngulfId, engulf);
            _properties.SetFloat(ChokeId, choke);
            _renderer.SetPropertyBlock(_properties);
            _renderer.enabled = true;
        }

        public void Hide()
        {
            if (_renderer != null) _renderer.enabled = false;
        }

        // 頂点の位置はシェーダーがuvから決めるので、ここではuvとつながりだけを作る
        private static Mesh CreateMesh()
        {
            var uv = new Vector2[(Around + 1) * (Along + 1)];
            for (int ring = 0; ring <= Along; ring++)
            for (int side = 0; side <= Around; side++)
                uv[ring * (Around + 1) + side] = new Vector2(side / (float)Around, ring / (float)Along);

            var triangles = new int[Around * Along * 6];
            int next = 0;
            // 奥から手前の順に描く
            for (int ring = Along - 1; ring >= 0; ring--)
            for (int side = 0; side < Around; side++)
            {
                int near = ring * (Around + 1) + side;
                int far = near + Around + 1;
                triangles[next++] = near;
                triangles[next++] = near + 1;
                triangles[next++] = far;
                triangles[next++] = near + 1;
                triangles[next++] = far + 1;
                triangles[next++] = far;
            }

            return new Mesh
            {
                name = "GuestThroat",
                vertices = new Vector3[uv.Length],
                uv = uv,
                triangles = triangles,
                // シェーダーで動かす分も含めた大きさ。小さいと、画面の外にあると間違えられて消える
                bounds = new Bounds(Vector3.zero, Vector3.one * 2f)
            };
        }
    }
}
