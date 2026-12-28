using System;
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

        [MenuItem("HeatSeeker/洋館の外観を作る")]
        private static void Create()
        {
            Mesh mesh = SaveMesh(MansionExteriorModel.Build());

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

        // 前に作ったメッシュがあれば中身だけ入れ替え、シーンに置いた館からの参照を残す
        private static Mesh SaveMesh(ExteriorMesh model)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();

            mesh.Clear();
            mesh.SetVertices(model.Vertices);
            mesh.SetUVs(0, model.Uvs);
            mesh.subMeshCount = ExteriorMesh.SurfaceCount;
            for (int i = 0; i < ExteriorMesh.SurfaceCount; i++) mesh.SetTriangles(model.TrianglesOf(i), i);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            if (isNew) AssetDatabase.CreateAsset(mesh, MeshPath);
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

        private static Texture2D LoadTexture(ExteriorSurface surface)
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
