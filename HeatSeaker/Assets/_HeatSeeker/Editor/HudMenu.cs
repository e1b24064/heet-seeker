using System.Collections.Generic;
using HeatSeeker.Core;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>画面の真ん中の点と、操作の表示を作る。英語の文章の一覧も、なければ作る。</summary>
    public static class HudMenu
    {
        private const string HudName = "HUD";
        private const string RingName = "Progress";
        // 輪は、22ドットの絵を2倍で出す
        private const float RingSize = 44f;
        private const float LabelY = -46f;
        private const string TextPath = "Assets/_HeatSeeker/Data/Texts_English.asset";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>
        {
            { TextKeys.PressFormat, "[E] {0}" },
            { TextKeys.HoldFormat, "[Hold E] {0}" },
            { TextKeys.ItemPrefix + ItemKind.Lighter, "Lighter" },
            { TextKeys.ItemPrefix + ItemKind.Firewood, "Firewood" },
            { TextKeys.ItemPrefix + ItemKind.Key, "Key" },
            { TextKeys.ItemPrefix + ItemKind.Battery, "Battery" },
            { TextKeys.ItemPrefix + ItemKind.GlowPlug, "Glow Plug" },
            { TextKeys.ItemPrefix + ItemKind.Antifreeze, "Antifreeze" },
            { TextKeys.ItemPrefix + ItemKind.DriveBelt, "Drive Belt" },
            { TextKeys.ItemPrefix + ItemKind.FrozenCan, "Frozen Coffee" },
            { TextKeys.ItemPrefix + ItemKind.WarmCan, "Hot Coffee" },
            { TextKeys.ItemPrefix + ItemKind.HandWarmer, "Hand Warmer" },
            { TextKeys.ItemPrefix + ItemKind.Brandy, "Brandy" },
            { TextKeys.ItemPrefix + ItemKind.Lighter + TextKeys.AboutSuffix, "My trusty lighter. Lets me see what's around me." },
            { TextKeys.LighterAboutHunted, "Light, but heat draws that thing in. Pick my moments." },
            { TextKeys.ItemPrefix + ItemKind.Firewood + TextKeys.AboutSuffix, "This would keep a fireplace burning for a while." },
            { TextKeys.ItemPrefix + ItemKind.Key + TextKeys.AboutSuffix, "It must fit one of the locked doors in here." },
            { TextKeys.ItemPrefix + ItemKind.Battery + TextKeys.AboutSuffix, "A battery for a snowcat. It still holds a charge." },
            { TextKeys.ItemPrefix + ItemKind.GlowPlug + TextKeys.AboutSuffix, "A glow plug. A snowcat won't start without one." },
            { TextKeys.ItemPrefix + ItemKind.Antifreeze + TextKeys.AboutSuffix, "Antifreeze for a snowcat. Not for drinking." },
            { TextKeys.ItemPrefix + ItemKind.DriveBelt + TextKeys.AboutSuffix, "A drive belt for a snowcat. Worn, but in one piece." },
            { TextKeys.ItemPrefix + ItemKind.FrozenCan + TextKeys.AboutSuffix, "Frozen solid. A fireplace could make it drinkable." },
            { TextKeys.ItemPrefix + ItemKind.WarmCan + TextKeys.AboutSuffix, "Still hot. Drinking it would warm me right up." },
            { TextKeys.ItemPrefix + ItemKind.HandWarmer + TextKeys.AboutSuffix, "Good for one use. It would keep me warm for a while." },
            { TextKeys.ItemPrefix + ItemKind.Brandy + TextKeys.AboutSuffix, "Brandy. I could run without tiring, but I'd get colder." },
            { TextKeys.AddFirewood, "Add Firewood" },
            { TextKeys.Fireplace, "Fireplace" },
            { TextKeys.NeedsFirewood, "Needs Firewood" },
            { TextKeys.HeatItem, "Heat" },
            { TextKeys.Drink, "Drink" },
            { TextKeys.UseWarmer, "Use" },
            { TextKeys.OpenDoor, "Open" },
            { TextKeys.CloseDoor, "Close" },
            { TextKeys.Locked, "Locked" },
            { TextKeys.Unlock, "Unlock" },
            { TextKeys.Unlocking, "Unlocking" },
            { TextKeys.BoardedUp, "Nailed Shut for Good" },
            { TextKeys.WontOpen, "Won't Open" },
            { TextKeys.InstallPart, "Install" },
            { TextKeys.NeedsParts, "Needs Parts" },
            { TextKeys.WarmingUp, "Warming Up" },
            { TextKeys.Board, "Get In" },
            { TextKeys.Escaped, "You Escaped" },
            { TextKeys.Frozen, "Frozen" },
            { TextKeys.ClearTime, "Clear Time  {0}" },
            { TextKeys.GameTitle, "HEAT SEEKER" },
            { TextKeys.IntroPlaceholder, "(Intro)" },
            { TextKeys.GameOver, "GAME OVER" },
            { TextKeys.PressAnyKey, "Press any key" },
            { TextKeys.Melt, "Melt" },
            { TextKeys.Flashlight, "Flashlight" },
            { TextKeys.LightSwitch, "Light Switch" },
            { TextKeys.MurmurSnowcat, "A snowcat. If I can find the missing parts, it'll get me out of here." },
            { TextKeys.MurmurFireplace, "If I bring some firewood here, I could warm myself up." },
            { TextKeys.MurmurLightSwitch, "Nothing. The power's out." },
            { TextKeys.MurmurFlashlight, "So this is the flashlight they keep here... Smashed to pieces. It's useless." },
            { TextKeys.ListSeparator, ", " },
            { TextKeys.PauseTitle, "PAUSED" },
            { TextKeys.Continue, "Continue" },
            { TextKeys.Settings, "Settings" },
            { TextKeys.ReturnToTitle, "Return to Title" },
            { TextKeys.LoseProgress, "Your progress will be lost." },
            { TextKeys.Cancel, "Cancel" },
            { TextKeys.Volume, "Volume" },
            { TextKeys.Sensitivity, "Mouse Sensitivity" },
            { TextKeys.Brightness, "Brightness" },
            { TextKeys.Language, "Language" },
            { TextKeys.LanguageName, "English" },
            { TextKeys.Back, "Back" },
            { TextKeys.StartGame, "Start" },
            { TextKeys.Notes, "Notes" },
            { TextKeys.QuitGame, "Quit" },
            { TextKeys.ReadNote, "Read" },
            { TextKeys.EmptySlot, "Empty" },
            { TextKeys.SwitchItem, "Switch" },
            { TextKeys.CloseInventory, "Close" },
            { TextKeys.FeelsFine, "I can still move." },
            { TextKeys.FeelsCold, "It's cold." },
            { TextKeys.FeelsNumb, "I can't feel my fingers." },
            { TextKeys.FeelsSleepy, "So sleepy..." },
            { TextKeys.FeelsNothing, "....." },
            { TextKeys.NoteHint, "[W / S] Scroll    [Esc] Close" },
        };

        [MenuItem("HeatSeeker/照準と操作の表示を付ける")]
        private static void Place()
        {
            var interaction = Object.FindObjectOfType<PlayerInteraction>();
            if (interaction == null)
            {
                Debug.LogError("先に「扉と、凍った扉を置く」を実行する");
                return;
            }

            GameObject old = GameObject.Find(HudName);
            if (old != null) Undo.DestroyObjectImmediate(old);

            var hud = new GameObject(HudName);
            Undo.RegisterCreatedObjectUndo(hud, "照準と操作の表示を付ける");
            hud.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = hud.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            CrosshairView view = BuildCrosshair(hud);
            var presenter = hud.AddComponent<CrosshairPresenter>();
            Assign(presenter, "_view", view);
            Assign(presenter, "_texts", LoadOrCreateTexts());
            Assign(presenter, "_interaction", interaction);
            Assign(presenter, "_capture", interaction.GetComponent<PlayerCapture>());

            EditorSceneManager.MarkSceneDirty(hud.scene);
            Selection.activeGameObject = hud;
        }

        internal static CrosshairView BuildCrosshair(GameObject hud)
        {
            RectTransform root = Rect(hud.transform, "Crosshair", Vector2.zero, Vector2.zero);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            RectTransform dotRect = Rect(root, "Dot", Vector2.zero, new Vector2(5f, 5f));
            var dot = dotRect.gameObject.AddComponent<Image>();
            dot.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            dot.raycastTarget = false;

            RectTransform labelRect = Rect(root, "Label", new Vector2(0f, LabelY), new Vector2(600f, 40f));
            var label = labelRect.gameObject.AddComponent<Text>();
            label.font = UiParts.LoadDotFont();
            label.fontSize = 16;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.9f, 0.9f, 0.88f, 0.9f);
            label.raycastTarget = false;
            // 暖炉の前など、明るい所でも読めるようにする
            var shadow = labelRect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);

            var view = root.gameObject.AddComponent<CrosshairView>();
            Assign(view, "_group", group);
            Assign(view, "_dot", dot);
            Assign(view, "_label", label);
            AddRing(view);
            return view;
        }

        /// <summary>今あるシーンの照準に、進み具合の輪がなければ足す。</summary>
        internal static void EnsureRing()
        {
            foreach (CrosshairView view in Object.FindObjectsOfType<CrosshairView>())
                if (view.transform.Find(RingName) == null) AddRing(view);
        }

        private static void AddRing(CrosshairView view)
        {
            RectTransform ring = Rect(view.transform, RingName, Vector2.zero, new Vector2(RingSize, RingSize));
            var group = ring.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            Sprite sprite = StatusMenu.LoadSprite("ProgressRing");
            AddRingImage(ring, "Rest", sprite, new Color(0f, 0f, 0f, 0.55f));
            Image fill = AddRingImage(ring, "Fill", sprite, new Color(0.9f, 0.9f, 0.88f, 0.95f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Radial360;
            fill.fillOrigin = (int)Image.Origin360.Top;
            fill.fillClockwise = true;
            fill.fillAmount = 0f;
            Assign(view, "_ring", group);
            Assign(view, "_ringFill", fill);
        }

        private static Image AddRingImage(Transform ring, string name, Sprite sprite, Color color)
        {
            var image = Rect(ring, name, Vector2.zero, new Vector2(RingSize, RingSize)).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        // 位置は、画面の真ん中から測る
        private static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        // 書き換えた文章は残し、足りない分だけを足す
        internal static TextTable LoadOrCreateTexts()
        {
            var table = AssetDatabase.LoadAssetAtPath<TextTable>(TextPath);
            if (table == null)
            {
                table = ScriptableObject.CreateInstance<TextTable>();
                AssetDatabase.CreateAsset(table, TextPath);
            }

            WriteTexts(table, English, overwrites: false);
            return table;
        }

        /// <summary>文章の一覧に書き足す。</summary>
        /// <param name="overwrites">すでにある文章も、書き直すか</param>
        internal static void WriteTexts(TextTable table, Dictionary<string, string> texts, bool overwrites = true)
        {
            var serialized = new SerializedObject(table);
            SerializedProperty entries = serialized.FindProperty("_entries");
            var written = new Dictionary<string, int>();
            for (int i = 0; i < entries.arraySize; i++)
                written[entries.GetArrayElementAtIndex(i).FindPropertyRelative("Key").stringValue] = i;

            foreach (KeyValuePair<string, string> text in texts)
            {
                if (!written.TryGetValue(text.Key, out int index))
                {
                    index = entries.arraySize;
                    entries.arraySize++;
                    entries.GetArrayElementAtIndex(index).FindPropertyRelative("Key").stringValue = text.Key;
                }
                else if (!overwrites) continue;
                entries.GetArrayElementAtIndex(index).FindPropertyRelative("Text").stringValue = text.Value;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
