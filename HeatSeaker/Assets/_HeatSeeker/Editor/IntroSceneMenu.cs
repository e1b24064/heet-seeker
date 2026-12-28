using System.Linq;
using HeatSeeker.Conversations;
using HeatSeeker.Core;
using HeatSeeker.Intro;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 導入のシーンを作る。車の中の会話と、館に着いて扉から入るまで。もう一度実行すると、中身を全部作り直す。
    /// 車の中の数字はどれも、車のモデルの原点から測ったm。xが右、zが前。
    /// </summary>
    public static class IntroSceneMenu
    {
        private const string IntroScene = "Assets/_HeatSeeker/Scenes/Intro.unity";
        internal const string MansionScene = "Assets/_HeatSeeker/Scenes/Mansion.unity";
        private const string CarScriptPath = "Assets/_HeatSeeker/Data/IntroConversation.asset";
        private const string ArrivalScriptPath = "Assets/_HeatSeeker/Data/ArrivalConversation.asset";
        private const string DriverPath = "Assets/ThirdParty/FabPrivate/psxprop_male_character_02_rigged/Driver.prefab";

        // 車の原点は、地面からこの高さにある
        internal const float CarHeight = 0.71f;
        internal const float VertexGrid = 250f;
        internal static readonly Color NightColor = new Color(0.011f, 0.015f, 0.026f);
        private static readonly Vector3 Eye = new Vector3(0.33f, 0.47f, -0.2f);
        private static readonly Vector3 WheelCenter = new Vector3(-0.525f, 0.091f, 0.233f);
        // ハンドルの面を、運転する人の方へ、少し上に向ける角度
        private const float WheelTilt = -25f;

        [MenuItem("HeatSeeker/導入のシーンを作る")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.OpenScene(IntroScene, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);
            RenderSettings.skybox = null;
            RenderSettings.reflectionIntensity = 0f;

            var root = new GameObject("CarRide");
            AddDarkness(root, MansionMenu.ProfilePath);
            Transform road = AddChild(root.transform, "Road", Vector3.zero);
            Transform[] chunks = IntroRoad.Build(road);
            Transform body = AddChild(root.transform, "CarBody", new Vector3(0f, CarHeight, 0f));
            GameObject car = IntroCar.Build(body);
            if (car == null) return;
            IntroCar.AddWipers(body);

            Transform wheel = AddWheel(body, car);
            var ride = root.AddComponent<CarRide>();
            UiParts.Assign(ride, "_body", body);
            UiParts.Assign(ride, "_wheel", wheel);
            AssignAll(ride, "_chunks", chunks);
            SetNumber(ride, "_chunkLength", RoadsideModel.Length);

            Transform head = AddChild(body, "DriverLookPoint", new Vector3(-0.466f, 0.46f, 0.1f));
            DriverPose driver = AddDriver(body, wheel);
            PassengerView view = AddPassenger(body, ride, head);
            Cigarette cigarette = IntroCar.AddCigarette(view.transform);
            IntroCar.AddLights(body);

            TextTable texts = HudMenu.LoadOrCreateTexts();
            HudMenu.WriteTexts(texts, IntroLines.Texts());
            GameObject canvas = UiParts.CreateCanvas("Conversation");
            Curtain curtain = AddCurtain(canvas.transform);
            ConversationView lines = IntroConversationView.Build(canvas.transform, texts);

            ArrivalDirector arrival = IntroArrival.Build(texts, curtain,
                parent => AddConversation(parent, lines, texts, ArrivalScriptPath, IntroLines.Arrival, IntroLines.InCar.Length + 1));
            var director = new GameObject("IntroDirector").AddComponent<IntroDirector>();
            UiParts.Assign(director, "_conversation", AddConversation(director.gameObject, lines, texts, CarScriptPath, IntroLines.InCar, 1));
            UiParts.Assign(director, "_view", view);
            UiParts.Assign(director, "_driver", driver);
            UiParts.Assign(director, "_cigarette", cigarette);
            UiParts.Assign(director, "_curtain", curtain);
            UiParts.Assign(director, "_stage", root);
            UiParts.Assign(director, "_arrival", arrival);

            CopyRetroCamera(scene, view.gameObject, VertexGrid);
            foreach (Camera camera in arrival.GetComponentsInChildren<Camera>(true)) CopyRetroCamera(scene, camera.gameObject, null);
            // 車の中が終わったら、進行役が出す
            arrival.gameObject.SetActive(false);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;
            Debug.Log("導入のシーンができた。このまま再生すると、車の中の会話から始まる");
        }

        /// <summary>この物が出ている間の、暗さと霧を決める。場面ごとに1つずつ付ける。</summary>
        internal static void AddDarkness(GameObject stage, string profilePath) =>
            UiParts.Assign(stage.AddComponent<Darkness>(), "_profile", AssetDatabase.LoadAssetAtPath<DarknessProfile>(profilePath));

        // ハンドルを、真ん中を軸に回せるようにする。手を置く場所も、一緒に回る
        internal static Transform AddWheel(Transform body, GameObject car)
        {
            Transform wheel = AddChild(body, "WheelCenter", WheelCenter);
            wheel.localRotation = Quaternion.Euler(WheelTilt, 180f, 0f);
            Transform model = car.GetComponentsInChildren<Transform>().FirstOrDefault(part => part.name == "Steering_wheel");
            if (model != null) model.SetParent(wheel, true);
            else Debug.LogWarning("車のモデルに、Steering_wheelという名前の部品がない");
            return wheel;
        }

        internal static DriverPose AddDriver(Transform body, Transform wheel)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DriverPath);
            if (prefab == null)
            {
                Debug.LogWarning($"運転する人がいない。配れない素材なので、自分で入れる：{DriverPath}");
                return null;
            }

            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, body);
            model.name = "Bob";
            model.transform.localPosition = new Vector3(-0.466f, -0.4f, -0.17f);
            var animator = model.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                Debug.LogWarning("Driverに、Animatorが付いていない。FBXのRigをHumanoidにしてから、もう一度作る", model);
                return null;
            }

            foreach (Renderer part in model.GetComponentsInChildren<Renderer>())
            {
                Material skin = IntroRoad.LoadOrCreate("M_IntroBob", "HeatSeeker/Retro Lit");
                if (part.sharedMaterial != null && skin.mainTexture == null) skin.mainTexture = part.sharedMaterial.mainTexture;
                part.sharedMaterial = skin;
                // 骨を大きく曲げるので、元の姿勢の範囲で画面の外と判断されて消えないようにする
                if (part is SkinnedMeshRenderer body3D) body3D.updateWhenOffscreen = true;
            }

            // ハンドルは運転する人の方を向いているので、左右が逆になる
            Transform leftHand = AddChild(wheel, "LeftHand", new Vector3(0.108f, 0.045f, 0.045f));
            Transform rightHand = AddChild(wheel, "RightHand", new Vector3(-0.108f, 0.045f, 0.045f));
            var pose = body.gameObject.AddComponent<DriverPose>();
            UiParts.Assign(pose, "_animator", animator);
            UiParts.Assign(pose, "_seat", AddChild(body, "Seat", new Vector3(-0.466f, 0f, -0.17f)));
            UiParts.Assign(pose, "_leftHand", leftHand);
            UiParts.Assign(pose, "_rightHand", rightHand);
            UiParts.Assign(pose, "_leftFoot", AddChild(body, "LeftFoot", new Vector3(-0.6f, -0.2f, 0.2f)));
            UiParts.Assign(pose, "_rightFoot", AddChild(body, "RightFoot", new Vector3(-0.36f, -0.2f, 0.21f)));
            return pose;
        }

        private static PassengerView AddPassenger(Transform body, CarRide ride, Transform driverHead)
        {
            Transform eye = AddChild(body, "Main Camera", Eye);
            eye.gameObject.tag = "MainCamera";
            var camera = eye.gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.006f, 0.008f, 0.014f);
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.03f;
            camera.farClipPlane = 200f;
            eye.gameObject.AddComponent<AudioListener>();

            var view = eye.gameObject.AddComponent<PassengerView>();
            UiParts.Assign(view, "_ride", ride);
            UiParts.Assign(view, "_driver", driverHead);
            return view;
        }

        // 館のカメラと同じPS1風の効果を、同じ設定で付ける
        /// <param name="vertexGrid">頂点の揺れの細かさ。nullなら、館と同じ</param>
        internal static void CopyRetroCamera(Scene scene, GameObject target, float? vertexGrid)
        {
            Scene mansion = EditorSceneManager.OpenScene(MansionScene, OpenSceneMode.Additive);
            Camera source = mansion.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Camera>(true))
                .FirstOrDefault(camera => camera.CompareTag("MainCamera"));
            if (source != null)
            {
                foreach (MonoBehaviour effect in source.GetComponents<MonoBehaviour>())
                {
                    if (effect == null || !effect.GetType().Name.StartsWith("PSX")) continue;
                    ComponentUtility.CopyComponent(effect);
                    ComponentUtility.PasteComponentAsNew(target);
                }
                // 車の中は物が近いので、頂点の揺れを館より細かくする
                foreach (MonoBehaviour effect in target.GetComponents<MonoBehaviour>())
                {
                    if (vertexGrid == null) break;
                    var serialized = new SerializedObject(effect);
                    SerializedProperty grid = serialized.FindProperty("_VertexGridResolution");
                    if (grid == null) continue;
                    grid.floatValue = vertexGrid.Value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            EditorSceneManager.CloseScene(mansion, true);
            SceneManager.SetActiveScene(scene);
        }

        internal static Curtain AddCurtain(Transform canvas)
        {
            RectTransform rect = UiParts.CreateFull(canvas, "Curtain");
            var image = rect.gameObject.AddComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;
            return rect.gameObject.AddComponent<Curtain>();
        }

        /// <param name="firstNumber">最初のセリフの、台本の通し番号</param>
        private static ConversationPresenter AddConversation(GameObject owner, ConversationView view, TextTable texts,
            string scriptPath, IntroLines.Line[] lines, int firstNumber)
        {
            var presenter = owner.AddComponent<ConversationPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_texts", texts);
            UiParts.Assign(presenter, "_script", WriteScript(scriptPath, lines, firstNumber));
            return presenter;
        }

        private static ConversationScript WriteScript(string path, IntroLines.Line[] source, int firstNumber)
        {
            var script = AssetDatabase.LoadAssetAtPath<ConversationScript>(path);
            if (script == null)
            {
                script = ScriptableObject.CreateInstance<ConversationScript>();
                AssetDatabase.CreateAsset(script, path);
            }

            var serialized = new SerializedObject(script);
            SerializedProperty lines = serialized.FindProperty("_lines");
            lines.arraySize = source.Length;
            for (int i = 0; i < source.Length; i++)
            {
                IntroLines.Line line = source[i];
                SerializedProperty target = lines.GetArrayElementAtIndex(i);
                target.FindPropertyRelative("SpeakerKey").stringValue = line.Speaker;
                target.FindPropertyRelative("TextKey").stringValue = IntroLines.KeyOf(firstNumber + i);
                target.FindPropertyRelative("Cue").intValue = (int)line.Cue;
                target.FindPropertyRelative("Pause").floatValue = line.Pause;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return script;
        }

        internal static Transform AddChild(Transform parent, string name, Vector3 position)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            return child;
        }

        internal static void AssignAll(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetNumber(Object target, string field, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
