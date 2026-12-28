using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>画面の左上の体温と、左端のスタミナの線を作る。もう一度実行すると、作り直す。</summary>
    public static class StatusMenu
    {
        private const string RootName = "StatusHUD";
        private const float Margin = 48f;

        private static readonly Color Behind = new Color(0f, 0f, 0f, 0.45f);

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
            RectTransform corner = AddCorner(root.transform, "Temperature", new Vector2(0f, 1f), new Vector2(Margin, -36f), new Vector2(170f, 64f));
            RectTransform body = UiParts.CreateFull(corner, "Body");

            Text label = UiParts.AddPlainText(body, "Percent", 38, new Vector2(0f, 8f), new Vector2(170f, 48f), Color.white);
            label.alignment = TextAnchor.MiddleLeft;
            // 暖炉の前など、明るい所でも読めるようにする
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            Image fill = AddBar(body, new Vector2(0f, -26f), new Vector2(170f, 5f));

            var view = corner.gameObject.AddComponent<TemperatureView>();
            UiParts.Assign(view, "_group", AddGroup(corner));
            UiParts.Assign(view, "_body", body);
            UiParts.Assign(view, "_label", label);
            UiParts.Assign(view, "_fill", fill);

            var presenter = root.AddComponent<TemperaturePresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_temperature", temperature);
            UiParts.Assign(presenter, "_capture", capture);
            UiParts.Assign(presenter, "_browsing", browsing);
        }

        private static void BuildStamina(GameObject root, PlayerMovement movement, PlayerCapture capture)
        {
            var size = new Vector2(6f, 280f);
            RectTransform side = AddCorner(root.transform, "Stamina", new Vector2(0f, 0.5f), new Vector2(Margin, 0f), size);
            Image fill = AddBar(side, Vector2.zero, size);

            var view = side.gameObject.AddComponent<StaminaView>();
            UiParts.Assign(view, "_group", AddGroup(side));
            UiParts.Assign(view, "_fill", fill);

            var presenter = root.AddComponent<StaminaPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_movement", movement);
            UiParts.Assign(presenter, "_capture", capture);
        }

        // 画面の端から測って置く
        private static RectTransform AddCorner(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            RectTransform rect = UiParts.CreateRect(parent, name, position, size);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            return rect;
        }

        /// <returns>残りに合わせて、端を動かす線</returns>
        private static Image AddBar(Transform parent, Vector2 position, Vector2 size)
        {
            RectTransform back = UiParts.CreateRect(parent, "Bar", position, size);
            AddImage(back).color = Behind;
            return AddImage(UiParts.CreateFull(back, "Fill"));
        }

        private static Image AddImage(RectTransform rect)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            return image;
        }

        private static CanvasGroup AddGroup(RectTransform rect)
        {
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            return group;
        }
    }
}
