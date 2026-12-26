using System.IO;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Option C Enhancement: Adds VIP Golden Customers (every 4th guest pays 2x Gold Coins!),
    /// the offline Daily Chef Challenge (+50 Gold Coins, zero streak punishment!),
    /// and a cheerful Daily Goal completion pop-up notification + "!" badge on the 3-line menu.
    /// </summary>
    public static class LittleChefOptionCDailyBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private const string BadgeDotPath = "Assets/Art/UI/ui_badge_dot.png";

        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color GoldColor = new Color(0.96f, 0.72f, 0.14f, 1f);
        private static readonly Color SoftGoldToast = new Color(1f, 0.92f, 0.62f, 1f);
        private static readonly Color AlertRed = new Color(0.92f, 0.24f, 0.22f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);

        [MenuItem("Little Chef/Enhancements/Option C: Add VIP Guests & Daily Challenge", false, 102)]
        public static void BuildOptionC()
        {
            Sprite badgeDotSprite = EnsureBadgeDotSprite();

            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            GameObject mgrRoot = GameObject.Find("Managers");
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (mgrRoot == null || canvasTr == null) return;

            Transform safeRoot = canvasTr.Find("SafeAreaRoot") ?? canvasTr;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");
            Sprite coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_coin.png");

            DailyChallengeManager dMgr = mgrRoot.GetComponent<DailyChallengeManager>() ?? mgrRoot.AddComponent<DailyChallengeManager>();
            SerializedObject dmSO = new SerializedObject(dMgr);
            dmSO.FindProperty("economyManager").objectReferenceValue = mgrRoot.GetComponent<EconomyManager>();
            dmSO.ApplyModifiedPropertiesWithoutUndo();

            Transform oldPanel = canvasTr.Find("DailyChallengePanel");
            if (oldPanel != null) Object.DestroyImmediate(oldPanel.gameObject);

            GameObject panel = new GameObject("DailyChallengePanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTr, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = Vector2.zero; pRt.anchorMax = Vector2.one; pRt.offsetMin = Vector2.zero; pRt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.68f);

            GameObject card = Card("DailyCard", panel.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(820f, 640f));
            Txt("Title", card.transform, uiFont, "Daily Chef Goal (+50 Coins!)", 38, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.86f), new Vector2(740f, 66f));
            Text chTitle = Txt("ChallengeTitle", card.transform, uiFont, "Serve Any 3 Orders", 32, FontStyle.Bold, GoldColor, TextAnchor.MiddleCenter);
            chTitle.rectTransform.SetRect(new Vector2(0.5f, 0.66f), new Vector2(740f, 68f));
            Text progTxt = Txt("ProgressText", card.transform, uiFont, "Progress: 0 / 3", 30, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter);
            progTxt.rectTransform.SetRect(new Vector2(0.5f, 0.51f), new Vector2(740f, 52f));
            Text fbTxt = Txt("FeedbackText", card.transform, uiFont, "100% Offline • Bonus coins every day!", 24, FontStyle.Normal, SoftBlue, TextAnchor.MiddleCenter);
            fbTxt.rectTransform.SetRect(new Vector2(0.5f, 0.40f), new Vector2(740f, 48f));
            Button claimBtn = Btn("ClaimButton", card.transform, uiFont, rounded, "KEEP COOKING!", FreshGreen, Color.white, 30, new Vector2(0.5f, 0.24f), new Vector2(460f, 92f));
            Button closeBtn = Btn("CloseButton", card.transform, uiFont, rounded, "Close", SoftBlue, Color.white, 28, new Vector2(0.5f, 0.085f), new Vector2(280f, 66f));

            DailyChallengeUI dUI = panel.AddComponent<DailyChallengeUI>();
            SerializedObject duSO = new SerializedObject(dUI);
            duSO.FindProperty("dailyManager").objectReferenceValue = dMgr;
            duSO.FindProperty("panelRoot").objectReferenceValue = panel;
            duSO.FindProperty("challengeTitleText").objectReferenceValue = chTitle;
            duSO.FindProperty("progressText").objectReferenceValue = progTxt;
            duSO.FindProperty("feedbackText").objectReferenceValue = fbTxt;
            duSO.FindProperty("claimButton").objectReferenceValue = claimBtn;
            duSO.FindProperty("claimButtonText").objectReferenceValue = claimBtn.GetComponentInChildren<Text>();
            duSO.FindProperty("claimButtonImage").objectReferenceValue = claimBtn.GetComponent<Image>();
            duSO.FindProperty("closeButton").objectReferenceValue = closeBtn;
            duSO.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);

            GameObject dailyBtnBadge = null;
            QuickMenuUI qmUI = Object.FindAnyObjectByType<QuickMenuUI>(FindObjectsInactive.Include);
            if (qmUI != null)
            {
                Transform qmCard = qmUI.transform.Find("QuickMenuCard");
                if (qmCard != null)
                {
                    qmCard.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 840f);
                    SetY(qmCard, "Title", 0.93f, 540f, 50f);
                    SetY(qmCard, "MenuShopButton", 0.79f, 560f, 96f);
                    SetY(qmCard, "MenuDecorButton", 0.64f, 560f, 96f);
                    SetY(qmCard, "MenuLevelMapButton", 0.50f, 560f, 74f);
                    SetY(qmCard, "MenuStickerBookButton", 0.39f, 560f, 74f);

                    Transform oldD = qmCard.Find("MenuDailyButton");
                    if (oldD != null) Object.DestroyImmediate(oldD.gameObject);
                    Button dailyBtn = Btn("MenuDailyButton", qmCard, uiFont, rounded, "Daily Goal (+50 Coins)", GoldColor, WarmEspresso, 26, new Vector2(0.5f, 0.28f), new Vector2(560f, 72f));
                    dailyBtnBadge = CreateAlertBadge("DailyMenuBadge", dailyBtn.transform, badgeDotSprite, uiFont, new Vector2(0.95f, 0.88f), 42f);
                    dailyBtnBadge.SetActive(false);

                    SetY(qmCard, "MenuSettingsButton", 0.17f, 560f, 66f);
                    SetY(qmCard, "CloseQuickMenu", 0.065f, 260f, 52f);

                    SerializedObject qmSO = new SerializedObject(qmUI);
                    qmSO.FindProperty("dailyChallengeButton").objectReferenceValue = dailyBtn;
                    qmSO.FindProperty("dailyChallengeUI").objectReferenceValue = dUI;
                    qmSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(qmUI);
                }
            }

            // Cute red "!" badge on the top-right 3-line Quick Menu button
            GameObject quickMenuBadge = null;
            Transform quickMenuBtnTr = safeRoot.Find("QuickMenuButton");
            if (quickMenuBtnTr != null)
            {
                Transform oldB = quickMenuBtnTr.Find("DailyReadyBadge");
                if (oldB != null) Object.DestroyImmediate(oldB.gameObject);
                quickMenuBadge = CreateAlertBadge("DailyReadyBadge", quickMenuBtnTr, badgeDotSprite, uiFont, new Vector2(0.92f, 0.92f), 36f);
                quickMenuBadge.SetActive(false);
            }

            // Always-active notifier + non-blocking golden pop-up toast when Daily Goal completes
            Transform oldNotifier = safeRoot.Find("DailyGoalNotifier");
            if (oldNotifier != null) Object.DestroyImmediate(oldNotifier.gameObject);

            GameObject notifierGo = new GameObject("DailyGoalNotifier", typeof(RectTransform));
            notifierGo.transform.SetParent(safeRoot, false);
            RectTransform nRt = notifierGo.GetComponent<RectTransform>();
            nRt.anchorMin = Vector2.zero; nRt.anchorMax = Vector2.one; nRt.offsetMin = Vector2.zero; nRt.offsetMax = Vector2.zero;

            GameObject toastBorder = Card("DailyGoalToastCard", notifierGo.transform, rounded, GoldColor, new Vector2(0.5f, 0.79f), new Vector2(820f, 132f));
            Button toastBtn = toastBorder.AddComponent<Button>();
            toastBtn.targetGraphic = toastBorder.GetComponent<Image>();

            GameObject toastInner = Card("Inner", toastBorder.transform, rounded, SoftGoldToast, new Vector2(0.5f, 0.5f), new Vector2(806f, 118f));
            toastInner.GetComponent<Image>().raycastTarget = false;

            if (coinSprite != null)
            {
                GameObject iconGo = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(toastInner.transform, false);
                iconGo.GetComponent<RectTransform>().SetRect(new Vector2(0.10f, 0.5f), new Vector2(80f, 80f));
                Image ic = iconGo.GetComponent<Image>();
                ic.sprite = coinSprite;
                ic.preserveAspect = true;
                ic.raycastTarget = false;
            }

            Txt("ToastTitle", toastInner.transform, uiFont, "Daily Goal Complete!", 30, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleLeft)
                .rectTransform.SetRect(new Vector2(0.51f, 0.67f), new Vector2(540f, 44f));
            Txt("ToastSub", toastInner.transform, uiFont, "Open 3-line Menu -> Daily Goal (+50 Coins)", 22, FontStyle.Bold, new Color(0.50f, 0.28f, 0.08f, 1f), TextAnchor.MiddleLeft)
                .rectTransform.SetRect(new Vector2(0.51f, 0.30f), new Vector2(540f, 38f));

            Button dismissBtn = Btn("DismissButton", toastBorder.transform, uiFont, badgeDotSprite, "X", Color.white, Color.white, 24, new Vector2(0.945f, 0.50f), new Vector2(54f, 54f));
            Image dismissImg = dismissBtn.GetComponent<Image>();
            dismissImg.type = Image.Type.Simple;
            dismissImg.preserveAspect = true;
            dismissImg.color = badgeDotSprite != null ? Color.white : AlertRed;
            toastBorder.SetActive(false);

            DailyGoalNotificationUI notifUI = notifierGo.AddComponent<DailyGoalNotificationUI>();
            SerializedObject nSO = new SerializedObject(notifUI);
            nSO.FindProperty("dailyManager").objectReferenceValue = dMgr;
            nSO.FindProperty("toastRoot").objectReferenceValue = toastBorder;
            nSO.FindProperty("toastCardRect").objectReferenceValue = toastBorder.GetComponent<RectTransform>();
            nSO.FindProperty("toastButton").objectReferenceValue = toastBtn;
            nSO.FindProperty("dismissButton").objectReferenceValue = dismissBtn;
            nSO.FindProperty("dailyChallengeUI").objectReferenceValue = dUI;
            nSO.FindProperty("quickMenuBadge").objectReferenceValue = quickMenuBadge;
            nSO.FindProperty("dailyButtonBadge").objectReferenceValue = dailyBtnBadge;
            nSO.ApplyModifiedPropertiesWithoutUndo();

            foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            {
                if (b.GetComponent<ButtonPopSFX>() == null) b.gameObject.AddComponent<ButtonPopSFX>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            Debug.Log("Option C added! VIP Guests (2x coins), Daily Chef Goal (+50 coins), completion pop-up & 3-line menu badge are live!");
        }

        private static GameObject CreateAlertBadge(string name, Transform parent, Sprite circleSprite, Font uiFont, Vector2 anchor, float size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().SetRect(anchor, new Vector2(size, size));
            Image im = go.GetComponent<Image>();
            im.sprite = circleSprite;
            im.preserveAspect = true;
            im.color = circleSprite != null ? Color.white : AlertRed;
            im.raycastTarget = false;

            Text bang = Txt("Bang", go.transform, uiFont, "!", Mathf.RoundToInt(size * 0.68f), FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            RectTransform brt = bang.rectTransform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
            return go;
        }

        private static Sprite EnsureBadgeDotSprite()
        {
            string fullPath = Path.Combine(Application.dataPath, "Art/UI/ui_badge_dot.png");
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            const int sz = 64;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            Vector2 c = new Vector2((sz - 1) * 0.5f, (sz - 1) * 0.5f);
            float outerR = sz * 0.46f;
            float innerR = sz * 0.39f;

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), c);
                    if (d > outerR + 1f) tex.SetPixel(x, y, Color.clear);
                    else if (d > innerR)
                    {
                        float a = Mathf.Clamp01(outerR + 1f - d);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                    else
                    {
                        tex.SetPixel(x, y, AlertRed);
                    }
                }
            }
            tex.Apply();
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(BadgeDotPath, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(BadgeDotPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(BadgeDotPath);
        }

        private static void SetY(Transform p, string n, float y, float w, float h) { Transform t = p.Find(n); if (t != null) t.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, y), new Vector2(w, h)); }
        private static GameObject Card(string n, Transform p, Sprite s, Color c, Vector2 a, Vector2 sz) { var go = new GameObject(n, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false); go.GetComponent<RectTransform>().SetRect(a, sz); var im = go.GetComponent<Image>(); im.sprite = s; im.type = s != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go; }
        private static Button Btn(string n, Transform p, Font f, Sprite s, string label, Color bg, Color fg, int fs, Vector2 a, Vector2 sz) { var go = Card(n, p, s, bg, a, sz); var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>(); var t = Txt("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter); t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one; t.rectTransform.offsetMin = new Vector2(6, 4); t.rectTransform.offsetMax = new Vector2(-6, -4); return b; }
        private static Text Txt(string n, Transform p, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al) { var go = new GameObject(n, typeof(RectTransform), typeof(Text)); go.transform.SetParent(p, false); var t = go.GetComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t; }
        private static void SetRect(this RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
    }
}
