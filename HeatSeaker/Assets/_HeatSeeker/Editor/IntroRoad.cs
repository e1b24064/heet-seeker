using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>導入の雪道と、降る雪の、メッシュと素材を作って置く。</summary>
    internal static class IntroRoad
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Intro/";
        private const int SnowCount = 1500;

        /// <returns>並べてくり返す道</returns>
        public static Transform[] Build(Transform parent)
        {
            var chunks = new Transform[RoadsideModel.Count];
            Material material = LoadOrCreate("M_NightRoad", "HeatSeeker/Night Road");
            material.mainTexture = LoadTexture();
            for (int i = 0; i < chunks.Length; i++)
            {
                RoadsideModel model = RoadsideModel.Build(i);
                Mesh mesh = LoadOrCreateMesh($"Road{i}");
                mesh.SetVertices(model.Vertices);
                mesh.SetNormals(model.Normals);
                mesh.SetUVs(0, model.Uvs);
                mesh.SetTriangles(model.Triangles, 0);
                Finish(mesh);
                chunks[i] = AddRenderer(parent, $"Road{i}", mesh, material);
                chunks[i].localPosition = new Vector3(0f, 0f, i * RoadsideModel.Length);
            }

            AddRenderer(parent, "Snow", CreateFlakes("RoadSnow", SnowCount), LoadOrCreate("M_RoadSnow", "HeatSeeker/Road Snow"));
            return chunks;
        }

        /// <summary>雪の粒のメッシュ。頂点の位置には、動きの元になる0〜1の種を入れる。どこに描くかは、シェーダーが決める。</summary>
        internal static Mesh CreateFlakes(string name, int count)
        {
            var random = new System.Random(24);
            var vertices = new Vector3[count * 4];
            var uvs = new Vector2[count * 4];
            var triangles = new int[count * 6];
            for (int i = 0; i < count; i++)
            {
                var seed = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                int first = i * 4;
                for (int corner = 0; corner < 4; corner++)
                {
                    vertices[first + corner] = seed;
                    uvs[first + corner] = new Vector2(corner == 1 || corner == 2 ? 1f : 0f, corner >= 2 ? 1f : 0f);
                }
                int[] order = { 0, 2, 1, 0, 3, 2 };
                for (int j = 0; j < order.Length; j++) triangles[i * 6 + j] = first + order[j];
            }

            Mesh mesh = LoadOrCreateMesh(name);
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            Finish(mesh);
            return mesh;
        }

        // シェーダーが頂点を動かすので、元の形のまま画面の外と判断されて消えないように、範囲を広げておく
        private static void Finish(Mesh mesh)
        {
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f);
            EditorUtility.SetDirty(mesh);
        }

        internal static Transform AddRenderer(Transform parent, string name, Mesh mesh, Material material)
        {
            var target = new GameObject(name);
            target.transform.SetParent(parent, false);
            target.AddComponent<MeshFilter>().sharedMesh = mesh;
            target.AddComponent<MeshRenderer>().sharedMaterial = material;
            return target.transform;
        }

        private static Mesh LoadOrCreateMesh(string name)
        {
            string path = $"{ArtFolder}{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh();
                AssetDatabase.CreateAsset(mesh, path);
            }
            mesh.Clear();
            return mesh;
        }

        /// <summary>素材を取り出す。なければ、そのシェーダーで作る。</summary>
        internal static Material LoadOrCreate(string name, string shader)
        {
            string path = $"{ArtFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>道と、道ばたの物の絵。</summary>
        internal static Texture2D LoadTexture()
        {
            const string Path = ArtFolder + "Roadside.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(Path);
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // 1枚に何種類も並べた絵なので、縮めた絵を作ると、隣の色が混ざる
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        }
    }
}
