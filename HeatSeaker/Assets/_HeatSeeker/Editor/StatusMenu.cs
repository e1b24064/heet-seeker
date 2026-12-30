using System.Linq;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>画面の左上に体温計、左下にスタミナゲージを作る。もう一度実行すると、作り直す。</summary>
    public static class StatusMenu
    {
        private const string RootName = "StatusHUD";
        private const string BrandyFillName = "BrandyFill";
        private const string BrandyIconName = "BrandyIcon";
        private const string ArtFolder = "Assets/_HeatSeeker/Art/UI/";
        private const int DigitCount = 3;

        // 1920×1080の画面での位置と大きさ。体温計は左上、スタミナは左下の角から測る
        private static readonly Vector2 ThermometerPosition = new Vector2(36f, -26f);
        private static readonly Vector2 ThermometerSize = new Vector2(440f, 58f);
        private static readonly Vector2 StaminaSize = new Vector2(54f, 345f);
        private static readonly Vector2 StaminaPosition = new Vector2(116f, 63f);
        private static readonly Vector2 BrandyIconSize = new Vector2(54f, 96f);
        private const float BrandyIconGap = 8f;
        // 体温計の左端から、丸い所の真ん中まで
        private const float BulbCenter = 29f;

        [MenuItem("HeatSeeker/体温とスタミナの表示を付ける")]
        private static void Place()
        {
            var temperature = Object.FindObjectOfType<PlayerTemperature>();
            var browsing = Object.FindObjectOfType<PlayerBrowsing>();
            if (temperature == null || browsing == null)
            {
                Debug.LogError("シーンに、体温と手のメニューの付いたPlayerがない。館のシーンを開いて実行する");
                return;
            }

            GameObject old = GameObject.Find(RootName);
            if (old != null) Undo.DestroyObjectImmediate(old);

            GameObject root = UiParts.CreateCanvas(RootName);
            Undo.RegisterCreatedObjectUndo(root, "体温とスタミナの表示を付ける");
            // ポーズや手のメニューより後ろに出す
            root.GetComponent<Canvas>().sortingOrder = -1;

            var capture = temperature.GetComponent<PlayerCapture>();
            BuildTemperature(root, temperature, capture, browsing);
            BuildStamina(root, temperature.GetComponent<PlayerMovement>(), capture);

            EditorSceneManager.MarkSceneDirty(root.scene);
            Selection.activeGameObject = root;
        }

        private static void BuildTemperature(GameObject root, PlayerTemperature temperature, PlayerCapture capture, PlayerBrowsing browsing)
        {
            RectTransform corner = AddCorner(root.transform, "Temperature", new Vector2(0f, 1f), ThermometerPosition, ThermometerSize);
            BuildThermometer(corner, root, temperature, capture, browsing, isInMenu: false);
        }

        /// <summary>手のメニューの中に、左上と同じ体温計を作る。同じ絵にして、同じ物だとひと目で分かるようにする。</summary>
        /// <param name="width">画面での幅。形の比は変えない</param>
        internal static void BuildMenuThermometer(Transform parent, Vector2 center, float width, PlayerTemperature temperature)
        {
            RectTransform place = UiParts.CreateRect(parent, "Temperature", center, ThermometerSize);
            place.localScale = Vector3.one * (width / ThermometerSize.x);
            BuildThermometer(place, place.gameObject, temperature, temperature.GetComponent<PlayerCapture>(), temperature.GetComponent<PlayerBrowsing>(), isInMenu: true);
        }

        private static void BuildThermometer(RectTransform corner, GameObject owner, PlayerTemperature temperature, PlayerCapture capture, PlayerBrowsing browsing, bool isInMenu)
        {
            RectTransform body = UiParts.CreateFull(corner, "Body");
            AddImage(body, "Tube", "ThermometerTube");
            Image fill = AddImage(body, "Fill", "ThermometerFill");
            MakeFilled(fill, Image.FillMethod.Horizontal);
            AddImage(body, "Ticks", "ThermometerTicks");

            RectTransform bulb = UiParts.CreateRect(body, "NumberInBulb", new Vector2(BulbCenter - ThermometerSize.x / 2f, 0f), new Vector2(46f, 23f));
            RectTransform rightEnd = UiParts.CreateRect(body, "NumberAtEnd", new Vector2(ThermometerSize.x / 2f + 8f, 0f), new Vector2(2f, 30f));

            var view = corner.gameObject.AddComponent<TemperatureView>();
            UiParts.Assign(view, "_group", AddGroup(corner));
            UiParts.Assign(view, "_body", body);
            UiParts.Assign(view, "_fill", fill);
            UiParts.Assign(view, "_number", BuildNumber(body));
            UiParts.Assign(view, "_bulb", bulb);
            UiParts.Assign(view, "_rightEnd", rightEnd);

            var presenter = owner.AddComponent<TemperaturePresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_temperature", temperature);
            UiParts.Assign(presenter, "_capture", capture);
            UiParts.Assign(presenter, "_browsing", browsing);
            var values = new SerializedObject(presenter);
            values.FindProperty("_isInMenu").boolValue = isInMenu;
            values.ApplyModifiedPropertiesWithoutUndo();
        }

        private static DigitLabel BuildNumber(Transform parent)
        {
            RectTransform rect = UiParts.CreateRect(parent, "Number", Vector2.zero, Vector2.zero);
            var label = rect.gameObject.AddComponent<DigitLabel>();
            Sprite[] sprites = Enumerable.Range(0, 10).Select(digit => LoadSprite($"Digit{digit}")).ToArray();
            Image[] digits = Enumerable.Range(0, DigitCount)
                .Select(i => AddImage(UiParts.CreateRect(rect, $"Digit{i}", Vector2.zero, Vector2.zero), sprites[0])).ToArray();
            AssignList(label, "_sprites", sprites);
            AssignList(label, "_digits", digits);
            return label;
        }

        /// <param name="capture">捕まることのない場面では、nullにする</param>
        internal static void BuildStamina(GameObject root, PlayerMovement movement, PlayerCapture capture)
        {
            RectTransform gauge = AddCorner(root.transform, "Stamina", Vector2.zero, StaminaPosition, StaminaSize);
            AddImage(gauge, "Tube", "StaminaTube");
            Image fill = AddImage(gauge, "Fill", "StaminaFill");
            MakeFilled(fill, Image.FillMethod.Vertical);

            var view = gauge.gameObject.AddComponent<StaminaView>();
            UiParts.Assign(view, "_group", AddGroup(gauge));
            UiParts.Assign(view, "_fill", fill);

            var presenter = root.AddComponent<StaminaPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_movement", movement);
            UiParts.Assign(presenter, "_capture", capture);
            // 導入の場面には、ブランデーがない
            if (capture != null) AddBrandy(view);
        }

        /// <summary>スタミナゲージに、ブランデーが効いている間の液と、瓶の絵を付ける。もう付いていれば、作り直す。</summary>
        internal static void AddBrandy(StaminaView view)
        {
            Transform gauge = view.transform;
            foreach (string name in new[] { BrandyFillName, BrandyIconName })
            {
                Transform old = gauge.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }

            Image fill = AddImage(gauge, BrandyFillName, "StaminaFillBrandy");
            MakeFilled(fill, Image.FillMethod.Vertical);
            fill.enabled = false;

            float height = (StaminaSize.y + BrandyIconSize.y) / 2f + BrandyIconGap;
            Image icon = AddImage(UiParts.CreateRect(gauge, BrandyIconName, new Vector2(0f, height), BrandyIconSize), LoadSprite("BrandyIcon"));
            icon.enabled = false;

            UiParts.Assign(view, "_brandyFill", fill);
            UiParts.Assign(view, "_brandyIcon", icon);
        }

        /// <param name="corner">測り始める画面の角。(0, 1)が左上、(0, 0)が左下</param>
        private static RectTransform AddCorner(Transform parent, string name, Vector2 corner, Vector2 position, Vector2 size)
        {
            RectTransform rect = UiParts.CreateRect(parent, name, position, size);
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = position;
            return rect;
        }

        private static Image AddImage(Transform parent, string name, string file) =>
            AddImage(UiParts.CreateFull(parent, name), LoadSprite(file));

        private static Image AddImage(RectTransform rect, Sprite sprite)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        // 左か下から、残りの分だけを見せる
        private static void MakeFilled(Image image, Image.FillMethod method)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = method;
            image.fillOrigin = 0;
        }

        private static CanvasGroup AddGroup(RectTransform rect)
        {
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            return group;
        }

        internal static Sprite LoadSprite(string file)
        {
            string path = $"{ArtFolder}{file}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            // 小さい画面でも、縁が欠けないようにする
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void AssignList(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
