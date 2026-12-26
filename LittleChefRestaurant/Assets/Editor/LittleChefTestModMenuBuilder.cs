using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Adds or cleanly removes the temporary QA Test Mod Menu from Restaurant.unity.
    /// </summary>
    public static class LittleChefTestModMenuBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color DevYellow = new Color(0.98f, 0.78f, 0.14f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);
        private static readonly Color SoftRed = new Color(0.86f, 0.34f, 0.28f, 1f);

        [MenuItem("Little Chef/Tools: Add Test Mod Menu (Temporary QA)", false, 90)]
        public static void AddTestModMenu()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            GameObject mgrRoot = GameObject.Find("Managers");

            if (canvasTr == null || safeRoot == null || mgrRoot == null)
            {
                Debug.LogError("Restaurant scene not ready. Run Phase 3-5 builders first.");
                return;
            }

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            RemoveObjects(canvasTr, safeRoot);

            // Small compact DEV badge button (won't block any gameplay!)
            Button devBtn = CreateButton("DevModButton", safeRoot, uiFont, rounded, "DEV", DevYellow, WarmBrown, 22, new Vector2(0.065f, 0.775f), new Vector2(104f, 54f));

            // Popup QA Panel
            GameObject panel = new GameObject("TestModMenuPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTr, false);
            Stretch(panel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            panel.GetComponent<Image>().color = new Color(0.10f, 0.08f, 0.06f, 0.66f);

            GameObject card = CreateCard("DevCard", panel.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(840f, 920f));
            Text title = CreateText("Title", card.transform, uiFont, "QA Test Mod Menu (Temporary)", 36, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.91f), new Vector2(760f, 64f));

            Text status = CreateText("StatusText", card.transform, uiFont, "Ready for testing! Remove before release.", 24, FontStyle.Bold, SoftBlue, TextAnchor.MiddleCenter);
            Place(status.rectTransform, new Vector2(0.5f, 0.83f), new Vector2(760f, 56f));

            Button add100 = CreateButton("Btn_Add100", card.transform, uiFont, rounded, "+100 Coins", FreshGreen, Color.white, 28, new Vector2(0.28f, 0.68f), new Vector2(330f, 90f));
            Button add500 = CreateButton("Btn_Add500", card.transform, uiFont, rounded, "+500 Coins", FreshGreen, Color.white, 28, new Vector2(0.72f, 0.68f), new Vector2(330f, 90f));
            Button zeroBtn = CreateButton("Btn_ZeroCoins", card.transform, uiFont, rounded, "Set Coins = 0", DevYellow, WarmBrown, 28, new Vector2(0.50f, 0.55f), new Vector2(690f, 84f));
            Button readyBtn = CreateButton("Btn_InstantReady", card.transform, uiFont, rounded, "Instant Ready (Stove / Fryer / Drink)", SoftBlue, Color.white, 26, new Vector2(0.50f, 0.42f), new Vector2(690f, 84f));
            Button prevLv = CreateButton("Btn_PrevLv", card.transform, uiFont, rounded, "← Prev Level", SoftBlue, Color.white, 26, new Vector2(0.28f, 0.29f), new Vector2(330f, 84f));
            Button nextLv = CreateButton("Btn_NextLv", card.transform, uiFont, rounded, "Next Level →", SoftBlue, Color.white, 26, new Vector2(0.72f, 0.29f), new Vector2(330f, 84f));
            Button resetBtn = CreateButton("Btn_ResetSave", card.transform, uiFont, rounded, "Reset Save (Fresh Level 1)", SoftRed, Color.white, 26, new Vector2(0.50f, 0.16f), new Vector2(690f, 80f));
            Button closeBtn = CreateButton("Btn_Close", card.transform, uiFont, rounded, "Close", WarmBrown, Color.white, 28, new Vector2(0.50f, 0.055f), new Vector2(300f, 70f));

            TestModMenuUI modUI = panel.AddComponent<TestModMenuUI>();
            SerializedObject so = new SerializedObject(modUI);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("statusText").objectReferenceValue = status;
            so.FindProperty("economyManager").objectReferenceValue = mgrRoot.GetComponent<EconomyManager>();
            so.FindProperty("levelManager").objectReferenceValue = mgrRoot.GetComponent<LevelManager>();
            so.FindProperty("upgradeManager").objectReferenceValue = mgrRoot.GetComponent<UpgradeManager>();
            so.FindProperty("kitchenController").objectReferenceValue = mgrRoot.GetComponent<KitchenController>();
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.FindProperty("add100CoinsBtn").objectReferenceValue = add100;
            so.FindProperty("add500CoinsBtn").objectReferenceValue = add500;
            so.FindProperty("setZeroCoinsBtn").objectReferenceValue = zeroBtn;
            so.FindProperty("instantFinishStationsBtn").objectReferenceValue = readyBtn;
            so.FindProperty("prevLevelBtn").objectReferenceValue = prevLv;
            so.FindProperty("nextLevelBtn").objectReferenceValue = nextLv;
            so.FindProperty("resetSaveBtn").objectReferenceValue = resetBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            UnityEditor.Events.UnityEventTools.AddPersistentListener(devBtn.onClick, modUI.Open);
            panel.SetActive(false);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            Debug.Log("Temporary QA Test Mod Menu added! Tap the yellow 'DEV' button in Play Mode.");
        }

        [MenuItem("Little Chef/Tools: Remove Test Mod Menu (Before Release)", false, 91)]
        public static void RemoveTestModMenu()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            RemoveObjects(canvasTr, safeRoot);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            Debug.Log("Temporary QA Test Mod Menu removed cleanly from Restaurant.unity!");
        }

        private static void RemoveObjects(Transform canvasTr, Transform safeRoot)
        {
            if (safeRoot != null)
            {
                Transform b = safeRoot.Find("DevModButton");
                if (b != null) Object.DestroyImmediate(b.gameObject);
            }
            if (canvasTr != null)
            {
                Transform p = canvasTr.Find("TestModMenuPanel");
                if (p != null) Object.DestroyImmediate(p.gameObject);
            }
        }

        private static GameObject CreateCard(string name, Transform parent, Sprite spr, Color c, Vector2 anchor, Vector2 sz)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), anchor, sz);
            Image im = go.GetComponent<Image>(); im.sprite = spr; im.type = spr != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c;
            return go;
        }

        private static Button CreateButton(string name, Transform parent, Font f, Sprite spr, string label, Color bg, Color fg, int fs, Vector2 anchor, Vector2 sz)
        {
            GameObject go = CreateCard(name, parent, spr, bg, anchor, sz);
            Button btn = go.AddComponent<Button>(); btn.targetGraphic = go.GetComponent<Image>();
            Text t = CreateText("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter);
            Stretch(t.rectTransform, 6, 4, 6, 4);
            return btn;
        }

        private static Text CreateText(string name, Transform parent, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
            return t;
        }

        private static void Place(RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
        private static void Stretch(RectTransform rt, float l, float b, float r, float t) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); }
    }
}
