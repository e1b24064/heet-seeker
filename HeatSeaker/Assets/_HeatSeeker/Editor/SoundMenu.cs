using System.Collections.Generic;
using System.IO;
using System.Linq;
using HeatSeeker.Audio;
using HeatSeeker.Mansion;
using HeatSeeker.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// Audioフォルダの音から一覧を作り、館のシーンに足音や風を付ける。
    /// もう一覧にある音は、素材だけを入れ直し、変えた大きさは残す。
    /// </summary>
    public static class SoundMenu
    {
        private const string AudioFolder = "Assets/_HeatSeeker/Audio";
        private const string CatalogPath = "Assets/_HeatSeeker/Resources/Sounds.asset";
        private const string MansionScene = "Assets/_HeatSeeker/Scenes/Mansion.unity";

        // これより長い音は、全部を広げずに、鳴らしながら読む（秒）
        private const float LongSeconds = 10f;

        [MenuItem("HeatSeeker/音を付ける")]
        private static void Place()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            int count = UpdateCatalog();
            EditorSceneManager.OpenScene(MansionScene);
            var player = Object.FindObjectOfType<PlayerMovement>();
            if (player == null)
            {
                Debug.LogError("館のシーンに、Playerがない");
                return;
            }

            AddIfMissing<PlayerFootsteps>(player.gameObject);
            AddIfMissing<PlayerBreathing>(player.gameObject);
            AddIfMissing<PlayerHearing>(player.gameObject);
            AddIfMissing<MansionAmbience>(player.gameObject);

            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            EditorSceneManager.SaveScene(player.gameObject.scene);
            Debug.Log($"音を{count}種類、一覧に入れた。大きさは {CatalogPath} で変えられる");
        }

        /// <summary>音のファイルを、一覧に入れる。</summary>
        /// <returns>音の種類の数</returns>
        internal static int UpdateCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<SoundCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<SoundCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            Dictionary<string, AudioClip[]> clips = FindClips();
            // ファイルを消した音は、一覧からも消す
            catalog.Sounds.RemoveAll(sound => !clips.ContainsKey(sound.Name));
            foreach (KeyValuePair<string, AudioClip[]> group in clips)
            {
                Sound sound = catalog.Sounds.Find(item => item.Name == group.Key);
                if (sound == null)
                {
                    sound = SoundDefaults.Create(group.Key);
                    catalog.Sounds.Add(sound);
                }
                sound.SetClips(group.Value);
            }
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return clips.Count;
        }

        private static Dictionary<string, AudioClip[]> FindClips()
        {
            string[] paths = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioFolder })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path).ToArray();
            foreach (string path in paths) ReadWhilePlayingIfLong(path);

            return paths.GroupBy(path => SoundDefaults.GroupOf(Path.GetFileNameWithoutExtension(path)))
                .ToDictionary(group => group.Key, group => group.Select(path => AssetDatabase.LoadAssetAtPath<AudioClip>(path)).ToArray());
        }

        private static void ReadWhilePlayingIfLong(string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (clip.length < LongSeconds || settings.loadType == AudioClipLoadType.CompressedInMemory) return;

            settings.loadType = AudioClipLoadType.CompressedInMemory;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        private static void AddIfMissing<T>(GameObject target) where T : Component
        {
            if (target.GetComponent<T>() == null) target.AddComponent<T>();
        }
    }
}
