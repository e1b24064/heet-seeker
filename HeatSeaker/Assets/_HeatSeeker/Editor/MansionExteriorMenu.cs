using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>導入で外から見る、洋館のPrefabを作る。もう一度実行すると、同じPrefabを作り直す。</summary>
    public static class MansionExteriorMenu
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Exterior/";
        private const string MeshPath = ArtFolder + "MansionExterior.asset";
        private const string PrefabPath = "Assets/_HeatSeeker/Prefabs/MansionExterior.prefab";

        /// <summary>洋館のPrefabを取り出す。なければ作る。</summary>
        internal static GameObject LoadOrCreate()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null) Create();
            return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        }

        [MenuItem("HeatSeeker/洋館の外観を作る")]
        private static void Create()
        {
            Mesh mesh = SaveMesh(MansionExteriorModel.Build(), MeshPath);

            var root = new GameObject("MansionExterior");
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            root.AddComponent<MeshRenderer>().sharedMaterials = Enum.GetValues(typeof(ExteriorSurface))
                .Cast<ExteriorSurface>().Select(LoadOrCreateMaterial).ToArray();
            root.AddComponent<MeshCollider>().sharedMesh = mesh;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Selection.activeObject = prefab;
            Debug.Log($"洋館の外観を作った：{PrefabPath}");
        }

        /// <summary>前に作ったメッシュがあれば中身だけ入れ替え、シーンに置いた物からの参照を残す。</summary>
        /// <param name="isSingle">素材を分けず、全部を1つの素材で塗るか</param>
        /// <param name="isSmooth">面の境目の角を消して、なだらかに照らすか</param>
        internal static Mesh SaveMesh(ExteriorMesh model, string path, bool isSingle = false, bool isSmooth = false)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();

            mesh.Clear();
            mesh.SetVertices(model.Vertices);
            mesh.SetUVs(0, model.Uvs);
            if (isSingle)
            {
                mesh.SetTriangles(Enumerable.Range(0, ExteriorMesh.SurfaceCount).SelectMany(model.TrianglesOf).ToList(), 0);
            }
            else
            {
                mesh.subMeshCount = ExteriorMesh.SurfaceCount;
                for (int i = 0; i < ExteriorMesh.SurfaceCount; i++) mesh.SetTriangles(model.TrianglesOf(i), i);
            }
            mesh.RecalculateNormals();
            if (isSmooth) SmoothNormals(mesh);
            mesh.RecalculateBounds();

            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private static Material LoadOrCreateMaterial(ExteriorSurface surface)
        {
            string path = $"{ArtFolder}M_Exterior{surface}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            bool isIce = surface == ExteriorSurface.Ice;
            material = new Material(Shader.Find("HeatSeeker/Retro Lit"))
            {
                // 氷は、雪の絵を青くして使う
                color = isIce ? new Color(0.75f, 0.9f, 1f) : Color.white,
                mainTexture = LoadTexture(isIce ? ExteriorSurface.Snow : surface)
            };
            // 大きな面が多く、歪ませると壁の絵が激しく曲がる
            material.SetFloat("_TextureWarp", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // 面ごとに分かれている同じ場所の頂点の、向きをそろえる
        internal static void SmoothNormals(Mesh mesh)
        {
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            var sums = new Dictionary<Vector3, Vector3>();
            for (int i = 0; i < vertices.Length; i++)
            {
                sums.TryGetValue(vertices[i], out Vector3 sum);
                sums[vertices[i]] = sum + normals[i];
            }
            mesh.SetNormals(vertices.Select(vertex => sums[vertex].normalized).ToList());
        }

        internal static Texture2D LoadTexture(ExteriorSurface surface)
        {
            string path = $"{ArtFolder}Exterior{surface}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Point;
            importer.wrapModeU = TextureWrapMode.Repeat;
            // 屋根の絵は軒から棟までで1枚なので、縦には繰り返さない
            importer.wrapModeV = surface == ExteriorSurface.Roof ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // 遠くから見た時に、瓦や石がちらつかないようにする
            importer.mipmapEnabled = true;
            // 窓と扉の絵は、2の累乗ではない。大きさを変えられると、にじむ
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
