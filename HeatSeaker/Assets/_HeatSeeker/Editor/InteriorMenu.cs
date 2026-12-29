using System;
using System.Collections.Generic;
using HeatSeeker.Mansion;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>館の壁紙、床、天井、絨毯の素材を作り、館に渡す。</summary>
    internal static class InteriorMenu
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Interior/";

        private static readonly Dictionary<InteriorSurface, string> Pictures = new Dictionary<InteriorSurface, string>
        {
            { InteriorSurface.GreenWall, "WallGreen" },
            { InteriorSurface.RoseWall, "WallRose" },
            { InteriorSurface.TiledWall, "WallTile" },
            { InteriorSurface.WoodFloor, "FloorWood" },
            { InteriorSurface.TiledFloor, "FloorTile" },
            { InteriorSurface.Carpet, "Carpet" },
            { InteriorSurface.Ceiling, "Ceiling" },
            { InteriorSurface.Trim, "Trim" },
        };

        public static void AssignMaterials(MansionBuilder builder)
        {
            var kinds = (InteriorSurface[])Enum.GetValues(typeof(InteriorSurface));
            var serialized = new SerializedObject(builder);
            SerializedProperty list = serialized.FindProperty("_parts.Interior");
            list.arraySize = kinds.Length;
            foreach (InteriorSurface kind in kinds) list.GetArrayElementAtIndex((int)kind).objectReferenceValue = LoadMaterial(kind);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static Material LoadMaterial(InteriorSurface surface)
        {
            string path = $"{ArtFolder}{Pictures[surface]}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // 遠くのちらつきを抑える。絨毯は1枚に何種類も詰めてあるので、縮めると隣の絵がにじむ
            importer.mipmapEnabled = surface != InteriorSurface.Carpet;
            // 壁の絵は、2の累乗ではない。大きさを変えられると、にじむ
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();

            string materialPath = $"{ArtFolder}M_{Pictures[surface]}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("HeatSeeker/Retro Lit"));
                // 大きな面が多く、歪ませると絵が激しく曲がる
                material.SetFloat("_TextureWarp", 0f);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
