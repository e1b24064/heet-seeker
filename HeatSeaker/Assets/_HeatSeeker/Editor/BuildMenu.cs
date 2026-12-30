using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>人に渡すための、Windows向けのビルドを作る。名前とアイコンも、ここでそろえる。</summary>
    public static class BuildMenu
    {
        private const string GameName = "HEAT SEEKER";
        private const string IconPath = "Assets/_HeatSeeker/Art/Icon/Icon.png";
        private const string HeadPath = "Assets/_HeatSeeker/Art/Guest/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri_fbx/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri.fbx";
        private const string FontFolder = "Assets/_HeatSeeker/Art/Fonts";
        // リポジトリには入らない場所
        private const string OutputFolder = "Builds";

        [MenuItem("HeatSeeker/人に渡すビルドを作る")]
        private static void Create()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("再生を止めてから、もう一度押す");
                return;
            }
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0 || !scenes[0].EndsWith("Title.unity"))
            {
                Debug.LogError("Build Settingsの一番上に、Titleシーンがない");
                return;
            }
            if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ApplySettings();
            AllowReadingHead();
            string folder = Path.Combine(OutputFolder, GameName);
            // 前のビルドのファイルが混ざらないようにする
            if (Directory.Exists(folder)) Directory.Delete(folder, true);

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(folder, GameName + ".exe"),
                targetGroup = BuildTargetGroup.Standalone,
                target = BuildTarget.StandaloneWindows64,
                // 開発用の機能を何も付けない
                options = BuildOptions.None,
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"ビルドに失敗した。エラーは{report.summary.totalErrors}個。上に出ている赤い文字を見る");
                return;
            }

            RemoveUnshippable(folder);
            CopyFontLicenses(folder);
            Debug.Log($"ビルドを作った。このフォルダを、丸ごとzipにして渡す：{Path.GetFullPath(folder)}");
            EditorUtility.RevealInFinder(folder);
        }

        private static void ApplySettings()
        {
            PlayerSettings.companyName = "HeatSeeker";
            PlayerSettings.productName = GameName;

            var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
            // Unknownは、どの機種でも使われる元のアイコン
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath) });
            AssetDatabase.SaveAssets();
        }

        // エンディングで顎の頂点を動かす。Unityの中では読めても、ビルドでは許可しておかないと読めない
        private static void AllowReadingHead()
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(HeadPath);
            if (importer.isReadable) return;

            importer.isReadable = true;
            importer.SaveAndReimport();
        }

        // 書体は、許可の文章を一緒に配る決まりになっている
        private static void CopyFontLicenses(string folder)
        {
            string target = Path.Combine(folder, "Licenses");
            Directory.CreateDirectory(target);
            foreach (string license in Directory.GetFiles(FontFolder, "*-OFL.txt"))
                File.Copy(license, Path.Combine(target, Path.GetFileName(license)), true);
        }

        // Unityが作る、渡してはいけない調査用のフォルダを取り除く
        private static void RemoveUnshippable(string folder)
        {
            foreach (string extra in Directory.GetDirectories(folder).Where(path => path.EndsWith("DoNotShip") || path.EndsWith("DontShipItWithYourGame")))
                Directory.Delete(extra, true);
        }
    }
}
