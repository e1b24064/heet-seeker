using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// Guestの霜を付け外しする。見比べて決めるための道具。
    /// </summary>
    public static class GuestFrostMenu
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Guest/";
        private const string BodyOriginal =
            Folder + "Meshy_AI_The_Pale_Gentleman_20261227_animated_unity_humanoid_Running/Meshy_AI_The_Pale_Gentleman_20261227_animated_unity_humanoid_Running.png";
        private const string HeadOriginal =
            Folder + "Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri_fbx/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri.png";

        // ライターの色に負けず、冷たい色が残る程度の弱い光。4つ目の値は強さ
        private static readonly Color Glow = new Color(0.03f, 0.05f, 0.09f, 1f);

        [MenuItem("HeatSeeker/Guestの霜/付ける")]
        private static void Add()
        {
            Apply("M_Guest", Folder + "Frost/Guest_Frost.png", Folder + "Frost/Guest_FrostGlow.png", Glow);
            Apply("M_GuestHead", Folder + "Frost/GuestHead_Frost.png", Folder + "Frost/GuestHead_FrostGlow.png", Glow);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("HeatSeeker/Guestの霜/外す")]
        private static void Remove()
        {
            Apply("M_Guest", BodyOriginal, null, Color.clear);
            Apply("M_GuestHead", HeadOriginal, null, Color.clear);
            AssetDatabase.SaveAssets();
        }

        private static void Apply(string materialName, string texturePath, string glowPath, Color glow)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>($"{Folder}{materialName}.mat");
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (material == null || texture == null)
            {
                Debug.LogError($"見つからない：{materialName} か {texturePath}");
                return;
            }

            Undo.RecordObject(material, "Guestの霜を変える");
            material.SetTexture("_MainTex", texture);
            material.SetTexture("_EmissiveTex",
                glowPath != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(glowPath) : null);
            material.SetColor("_EmissionColor", glow);
            EditorUtility.SetDirty(material);
        }
    }
}
