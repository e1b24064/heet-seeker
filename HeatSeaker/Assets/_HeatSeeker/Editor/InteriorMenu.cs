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
            // 絨毯は1枚に何種類も詰めてある
            bool hasMipmaps = surface != InteriorSurface.Carpet;
            return PictureMaterial.Load($"{ArtFolder}M_{Pictures[surface]}.mat", $"{ArtFolder}{Pictures[surface]}.png", hasMipmaps);
        }
    }
}
