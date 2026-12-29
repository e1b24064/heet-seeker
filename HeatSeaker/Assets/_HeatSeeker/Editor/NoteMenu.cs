using HeatSeeker.Notes;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>館に置くメモの形を作る。確認のために、読んだ記録を消すこともできる。</summary>
    public static class NoteMenu
    {
        private const string TextPath = "Assets/_HeatSeeker/Data/Notes_Japanese.txt";
        private const string PrefabPath = "Assets/_HeatSeeker/Prefabs/Items/Note_Placed.prefab";
        private const string PaperName = "Paper";

        [MenuItem("HeatSeeker/メモを全部読んでいないことにする")]
        private static void Forget()
        {
            TextAsset texts = LoadTexts();
            if (texts == null) return;

            NoteRecord.Clear(NoteBook.Parse(texts.text).Count);
            Debug.Log("メモを、全部読んでいないことにした。次の館では1枚目から置かれる");
        }

        /// <summary>今使う言語のメモ。</summary>
        internal static TextAsset LoadTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<TextAsset>(TextPath);
            if (texts == null) Debug.LogError($"{TextPath}がない");
            return texts;
        }

        internal static WorldNote LoadOrCreatePrefab()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<WorldNote>(PrefabPath);
            if (prefab != null)
            {
                // 前に作った物は、動きと光を残して、見た目だけを新しくする
                GameObject old = PrefabUtility.LoadPrefabContents(PrefabPath);
                Dress(old);
                PrefabUtility.SaveAsPrefabAsset(old, PrefabPath);
                PrefabUtility.UnloadPrefabContents(old);
                return AssetDatabase.LoadAssetAtPath<WorldNote>(PrefabPath);
            }

            var root = new GameObject("Note_Placed");
            Dress(root);
            var hit = root.AddComponent<BoxCollider>();
            hit.isTrigger = true;
            hit.size = new Vector3(0.24f, 0.2f, 0.28f);
            hit.center = new Vector3(0f, 0.1f, 0f);
            root.AddComponent<WorldNote>();
            // 持っていく物ではないと分かるように、色のない光にする
            ItemSetupMenu.AddGlow(root, new Color(0.85f, 0.85f, 0.9f));

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return saved.GetComponent<WorldNote>();
        }

        private static void Dress(GameObject root)
        {
            Transform old = root.transform.Find(PaperName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            PropParts.Add(root.transform, PaperName, "Note", PropParts.BuildNote());
        }
    }
}
