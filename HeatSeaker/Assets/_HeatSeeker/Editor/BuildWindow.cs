using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>人に渡すビルドの、版と保存先を選ぶウィンドウ。選んだ内容は、次に開いた時も残る。</summary>
    internal sealed class BuildWindow : EditorWindow
    {
        private const string StageKey = "HeatSeeker.Build.Stage";
        private const string NumberKey = "HeatSeeker.Build.Number";
        private const string FolderKey = "HeatSeeker.Build.Folder";
        private const string ZipKey = "HeatSeeker.Build.Zip";

        private BuildStage _stage;
        private string _number;
        private string _folder;
        private bool _makesZip;

        [MenuItem("HeatSeeker/人に渡すビルドを作る")]
        private static void Open()
        {
            var window = GetWindow<BuildWindow>("人に渡すビルド");
            window.minSize = new Vector2(480f, 220f);
        }

        private void OnEnable()
        {
            _stage = (BuildStage)EditorPrefs.GetInt(StageKey, (int)BuildStage.Beta);
            _number = EditorPrefs.GetString(NumberKey, "0.1");
            _folder = EditorPrefs.GetString(FolderKey, BuildMenu.DefaultFolder);
            _makesZip = EditorPrefs.GetBool(ZipKey, true);
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();
            _stage = (BuildStage)EditorGUILayout.Popup("種類", (int)_stage, BuildEdition.StageNames);
            _number = EditorGUILayout.TextField("版の番号", _number).Trim();
            EditorGUILayout.BeginHorizontal();
            _folder = EditorGUILayout.TextField("保存先", _folder);
            bool isChoosing = GUILayout.Button("選ぶ", GUILayout.Width(60f));
            EditorGUILayout.EndHorizontal();
            _makesZip = EditorGUILayout.Toggle("zipも作る", _makesZip);
            EditorGUILayout.Space();

            var edition = new BuildEdition(_stage, _number);
            string problem = BuildEdition.IsValidNumber(_number) ? BuildMenu.FindProblem(_folder) : "版の番号は「0.2」のように、数字と点だけで書く";
            EditorGUILayout.HelpBox(problem ?? $"「{edition.FolderName}」という名前で作る", problem == null ? MessageType.Info : MessageType.Error);

            EditorGUI.BeginDisabledGroup(problem != null);
            bool isCreating = GUILayout.Button("ビルドを作る", GUILayout.Height(32f));
            EditorGUI.EndDisabledGroup();

            if (isChoosing) ChooseFolder();
            if (!isCreating) return;

            Save();
            // 描いている途中でビルドを始めると、ウィンドウの表示が壊れる
            EditorApplication.delayCall += () => BuildMenu.Create(edition, _folder, _makesZip);
        }

        private void ChooseFolder()
        {
            string chosen = EditorUtility.OpenFolderPanel("ビルドの保存先", _folder, "");
            // 入力中の欄があると、前の文字が残って見える
            GUI.FocusControl(null);
            if (!string.IsNullOrEmpty(chosen)) _folder = chosen;
        }

        private void Save()
        {
            EditorPrefs.SetInt(StageKey, (int)_stage);
            EditorPrefs.SetString(NumberKey, _number);
            EditorPrefs.SetString(FolderKey, _folder);
            EditorPrefs.SetBool(ZipKey, _makesZip);
        }
    }
}
