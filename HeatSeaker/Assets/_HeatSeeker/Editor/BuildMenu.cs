using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 人に渡すための、Windows向けのビルドを作る。名前とアイコンも、ここでそろえる。
    /// どの版をどこに作るかは、BuildWindowで選ぶ。
    /// </summary>
    internal static class BuildMenu
    {
        private const string GameName = "HEAT SEEKER";
        private const string ExeName = GameName + ".exe";
        private const string IconPath = "Assets/_HeatSeeker/Art/Icon/Icon.png";
        private const string HeadPath = "Assets/_HeatSeeker/Art/Guest/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri_fbx/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri.fbx";
        private const string ReadMePath = "Assets/_HeatSeeker/Data/ReadMe.txt";
        private const string FontFolder = "Assets/_HeatSeeker/Art/Fonts";

        /// <summary>はじめに選ばれている保存先。プロジェクトの中で、ここだけはリポジトリに入らない。</summary>
        public static string DefaultFolder => Path.GetFullPath("Builds");

        /// <summary>ビルドを作る。</summary>
        /// <param name="edition">どの版か</param>
        /// <param name="parent">保存先。この中に、版の名前のフォルダを作る</param>
        /// <param name="makesZip">渡すためのzipも作るか</param>
        public static void Create(BuildEdition edition, string parent, bool makesZip)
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

            string folder = Path.Combine(parent, edition.FolderName);
            string zip = folder + ".zip";
            if (!ConfirmReplace(folder, zip)) return;
            if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ApplySettings(edition);
            AllowReadingHead();
            // 前のビルドのファイルが混ざらないようにする
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            if (File.Exists(zip)) File.Delete(zip);

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(folder, ExeName),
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
            // 公開する場所の決まりで、始める前に読める説明書がいる
            File.Copy(ReadMePath, Path.Combine(folder, "ReadMe.txt"), true);
            // 遊ぶ前に作るので、自分の遊んだ記録が混ざらない
            if (makesZip && !TryZip(parent, edition.FolderName))
            {
                Debug.LogWarning("zipだけ作れなかった。フォルダを右クリックして、手でzipにする");
                makesZip = false;
            }

            Debug.Log($"{edition.DisplayName}を作った。{(makesZip ? "このzipを渡す：" + zip : "このフォルダを、丸ごとzipにして渡す：" + folder)}");
            EditorUtility.RevealInFinder(makesZip ? zip : folder);
        }

        // Windowsに初めから入っているtarは、zipも作れる
        private static bool TryZip(string parent, string folderName)
        {
            try
            {
                var command = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "tar.exe"), $"-a -c -f {folderName}.zip {folderName}")
                {
                    WorkingDirectory = parent, UseShellExecute = false, CreateNoWindow = true,
                };
                using (Process zipping = Process.Start(command))
                {
                    zipping.WaitForExit();
                    return zipping.ExitCode == 0;
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return false;
            }
        }

        /// <summary>そこに作ってはいけない理由。作ってよければnull。</summary>
        public static string FindProblem(string parent)
        {
            // 初めの保存先は、まだなくても、ビルドする時に作られる
            if (parent != DefaultFolder && !Directory.Exists(parent)) return "保存先のフォルダがない";

            // リポジトリの中に作ると、大きなファイルや公開できない素材が、コミットに混ざる
            string repository = Path.GetFullPath("..");
            return IsInside(parent, repository) && !IsInside(parent, DefaultFolder)
                ? "リポジトリの中には作れない（Buildsフォルダの中は使える）" : null;
        }

        private static bool IsInside(string path, string folder)
        {
            return WithSeparator(path).StartsWith(WithSeparator(folder), StringComparison.OrdinalIgnoreCase);
        }

        private static string WithSeparator(string path) =>
            Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        // 同じ版をもう一度作る時は、前の物を消す。別の物が入っているフォルダは、消さない
        private static bool ConfirmReplace(string folder, string zip)
        {
            bool hasFolder = Directory.Exists(folder);
            if (!hasFolder && !File.Exists(zip)) return true;

            if (hasFolder && !File.Exists(Path.Combine(folder, ExeName)) && Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Debug.LogError($"ビルドではない物が入っているので、消さずにやめた：{folder}");
                return false;
            }
            return EditorUtility.DisplayDialog("同じ版のビルドがある",
                $"{folder}\n\n前のビルドを消して、作り直しますか？\n中のPlayLog（遊んだ記録）も消えます。", "作り直す", "やめる");
        }

        private static void ApplySettings(BuildEdition edition)
        {
            PlayerSettings.companyName = "HeatSeeker";
            // 名前に版を入れると、設定の保存先が版ごとに分かれてしまう
            PlayerSettings.productName = GameName;
            // 遊んだ記録に書かれるので、どの版で遊んだかが分かる
            PlayerSettings.bundleVersion = edition.Version;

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
