using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>ドット絵を貼った素材を作る。</summary>
    internal static class PictureMaterial
    {
        /// <summary>絵の読み込み方をそろえて、素材に貼る。素材がなければ作る。</summary>
        /// <param name="hasMipmaps">遠くのちらつきを抑える。1枚にいろいろな絵を詰めた物は、縮めると隣の絵がにじむので使わない</param>
        public static Material Load(string materialPath, string picturePath, bool hasMipmaps)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(picturePath);
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = hasMipmaps;
            // 2の累乗ではない絵もある。大きさを変えられると、にじむ
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();

            Material material = LoadOrCreate(materialPath);
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(picturePath);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>まだ絵を貼っていない素材。</summary>
        public static Material LoadOrCreate(string path)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit"));
            // 大きな面が多く、歪ませると絵が激しく曲がる
            material.SetFloat("_TextureWarp", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
