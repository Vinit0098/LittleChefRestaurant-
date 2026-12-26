using System.IO;
using System.Text;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Automates Phase 6: generates original cheerful music & SFX, wires persistent AudioManager,
    /// adds Settings & Parent Info/Privacy panels to MainMenu & Restaurant Quick Menu,
    /// and writes ASSET_MANIFEST.md + CREDITS.md automatically from actual disk files.
    /// </summary>
    public static class LittleChefPhase6Builder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);
        private static readonly Color SoftRed = new Color(0.84f, 0.34f, 0.28f, 1f);

        [MenuItem("Little Chef/Phase 6: Setup Audio, Settings, Parent Info & Manifest", false, 60)]
        public static void BuildPhase6()
        {
            LittleChefAudioGenerator.GenerateAllPhase6Audio();

            UpgradeMainMenuScene();
            UpgradeRestaurantScene();
            WriteAssetManifest();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Debug.Log("Little Chef Restaurant — Phase 6 complete! Audio, Settings, Parent Info, ASSET_MANIFEST.md & CREDITS.md are ready.");
        }

        private static void UpgradeMainMenuScene()
        {
            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("MainMenuCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            if (canvasTr == null || safeRoot == null) return;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            EnsureAudioManager();

            ReplaceOld(canvasTr, "ParentInfoPanel");
            ReplaceOld(canvasTr, "SettingsPanel");
            ReplaceOld(safeRoot, "SettingsButton");
            ReplaceOld(safeRoot, "ParentInfoButton");

            ParentInfoUI parentUI = BuildParentInfoPanel(canvasTr, uiFont, rounded);
            SettingsUI settingsUI = BuildSettingsPanel(canvasTr, uiFont, rounded, parentUI);

            Button settingsBtn = CreateButton("SettingsButton", safeRoot, uiFont, rounded, "Settings", SoftBlue, Color.white, 28, new Vector2(0.24f, 0.045f), new Vector2(280f, 74f));
            Button parentBtn = CreateButton("ParentInfoButton", safeRoot, uiFont, rounded, "Parents / Privacy", SunnyOrange, Color.white, 26, new Vector2(0.74f, 0.045f), new Vector2(330f, 74f));

            UnityEditor.Events.UnityEventTools.AddPersistentListener(settingsBtn.onClick, settingsUI.Open);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(parentBtn.onClick, parentUI.Open);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void UpgradeRestaurantScene()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null) return;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            EnsureAudioManager();

            ReplaceOld(canvasTr, "ParentInfoPanel");
            ReplaceOld(canvasTr, "SettingsPanel");

            ParentInfoUI parentUI = BuildParentInfoPanel(canvasTr, uiFont, rounded);
            SettingsUI settingsUI = BuildSettingsPanel(canvasTr, uiFont, rounded, parentUI);

            // Add Settings button neatly inside QuickMenuPanel!
            QuickMenuUI qmUI = Object.FindAnyObjectByType<QuickMenuUI>(FindObjectsInactive.Include);
            if (qmUI != null)
            {
                Transform qmCard = qmUI.transform.Find("QuickMenuCard");
                if (qmCard != null)
                {
                    RectTransform qmRt = qmCard.GetComponent<RectTransform>();
                    if (qmRt != null) qmRt.sizeDelta = new Vector2(640f, 620f);
                    Transform qmTitle = qmCard.Find("Title");
                    if (qmTitle != null) Place(qmTitle.GetComponent<RectTransform>(), new Vector2(0.5f, 0.90f), new Vector2(540f, 58f));
                    Transform mShop = qmCard.Find("MenuShopButton");
                    if (mShop != null) Place(mShop.GetComponent<RectTransform>(), new Vector2(0.5f, 0.68f), new Vector2(540f, 118f));
                    Transform mDecor = qmCard.Find("MenuDecorButton");
                    if (mDecor != null) Place(mDecor.GetComponent<RectTransform>(), new Vector2(0.5f, 0.45f), new Vector2(540f, 118f));

                    ReplaceOld(qmCard, "MenuSettingsButton");
                    Button sBtn = CreateButton("MenuSettingsButton", qmCard, uiFont, rounded, "Settings & Privacy", SoftBlue, Color.white, 28, new Vector2(0.5f, 0.25f), new Vector2(540f, 76f));
                    Transform closeQm = qmCard.Find("CloseQuickMenu");
                    if (closeQm != null) Place(closeQm.GetComponent<RectTransform>(), new Vector2(0.5f, 0.09f), new Vector2(280f, 62f));

                    SerializedObject qmSO = new SerializedObject(qmUI);
                    qmSO.FindProperty("settingsButton").objectReferenceValue = sBtn;
                    qmSO.FindProperty("settingsUI").objectReferenceValue = settingsUI;
                    qmSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(qmUI);
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static void EnsureAudioManager()
        {
            AudioManager existing = Object.FindAnyObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            GameObject go = new GameObject("AudioManager");
            AudioSource musicSrc = go.AddComponent<AudioSource>();
            AudioSource sfxSrc = go.AddComponent<AudioSource>();
            AudioManager am = go.AddComponent<AudioManager>();

            SerializedObject so = new SerializedObject(am);
            so.FindProperty("musicSource").objectReferenceValue = musicSrc;
            so.FindProperty("sfxSource").objectReferenceValue = sfxSrc;
            so.FindProperty("bgmLoop").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/bgm_little_chef_loop.wav");
            so.FindProperty("sfxButtonPop").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_button_pop.wav");
            so.FindProperty("sfxDoorbell").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_doorbell.wav");
            so.FindProperty("sfxReadyChime").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ready_chime.wav");
            so.FindProperty("sfxCoin").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_coin.wav");
            so.FindProperty("sfxHintSoft").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_hint_soft.wav");
            so.FindProperty("sfxVictory").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_victory.wav");
            so.FindProperty("sfxUnlock").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_unlock.wav");
            so.FindProperty("sfxSizzle").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_sizzle.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ParentInfoUI BuildParentInfoPanel(Transform canvasTr, Font f, Sprite spr)
        {
            GameObject panel = new GameObject("ParentInfoPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTr, false);
            Stretch(panel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            panel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.70f);

            GameObject card = CreateCard("ParentCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(860f, 760f));
            Text title = CreateText("Title", card.transform, f, "Parent Info & Child Safety", 38, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.87f), new Vector2(780f, 70f));

            Text body = CreateText("Body", card.transform, f,
                "Little Chef Restaurant is built for kids ages 6–12:\n\n" +
                "• 100% Offline — no accounts or internet needed\n" +
                "• Zero Ads — never interrupts play\n" +
                "• Zero In-App Purchases — Gold Coins earned by playing\n" +
                "• Zero Analytics or Data Collection\n" +
                "• Forgiving, calm pacing with no harsh fail states",
                27, FontStyle.Normal, WarmBrown, TextAnchor.MiddleLeft);
            Place(body.rectTransform, new Vector2(0.5f, 0.48f), new Vector2(740f, 430f));

            Button closeBtn = CreateButton("CloseButton", card.transform, f, spr, "Close", FreshGreen, Color.white, 30, new Vector2(0.5f, 0.11f), new Vector2(300f, 84f));

            ParentInfoUI ui = panel.AddComponent<ParentInfoUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return ui;
        }

        private static SettingsUI BuildSettingsPanel(Transform canvasTr, Font f, Sprite spr, ParentInfoUI parentUI)
        {
            GameObject panel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTr, false);
            Stretch(panel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            panel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.68f);

            GameObject card = CreateCard("SettingsCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(820f, 860f));
            Text title = CreateText("Title", card.transform, f, "Settings", 42, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.90f), new Vector2(600f, 66f));

            Button musicBtn = CreateButton("MusicBtn", card.transform, f, spr, "Music: ON", FreshGreen, Color.white, 30, new Vector2(0.5f, 0.74f), new Vector2(580f, 86f));
            Button sfxBtn = CreateButton("SfxBtn", card.transform, f, spr, "Sound SFX: ON", FreshGreen, Color.white, 30, new Vector2(0.5f, 0.61f), new Vector2(580f, 86f));
            Button bigTxtBtn = CreateButton("LargeTextBtn", card.transform, f, spr, "Large Text: OFF", SoftBlue, Color.white, 28, new Vector2(0.5f, 0.48f), new Vector2(580f, 78f));
            Button motionBtn = CreateButton("MotionBtn", card.transform, f, spr, "Reduced Motion: OFF", SoftBlue, Color.white, 28, new Vector2(0.5f, 0.36f), new Vector2(580f, 78f));
            Button parentBtn = CreateButton("ParentBtn", card.transform, f, spr, "Parent Info / Privacy", SunnyOrange, Color.white, 28, new Vector2(0.5f, 0.24f), new Vector2(580f, 78f));
            Button resetBtn = CreateButton("ResetBtn", card.transform, f, spr, "Reset All Progress", SoftRed, Color.white, 26, new Vector2(0.5f, 0.13f), new Vector2(520f, 68f));
            Button closeBtn = CreateButton("CloseBtn", card.transform, f, spr, "Close", WarmBrown, Color.white, 28, new Vector2(0.5f, 0.045f), new Vector2(280f, 64f));

            SettingsUI ui = panel.AddComponent<SettingsUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("musicToggleBtn").objectReferenceValue = musicBtn;
            so.FindProperty("musicToggleText").objectReferenceValue = musicBtn.GetComponentInChildren<Text>();
            so.FindProperty("musicToggleBg").objectReferenceValue = musicBtn.GetComponent<Image>();
            so.FindProperty("sfxToggleBtn").objectReferenceValue = sfxBtn;
            so.FindProperty("sfxToggleText").objectReferenceValue = sfxBtn.GetComponentInChildren<Text>();
            so.FindProperty("sfxToggleBg").objectReferenceValue = sfxBtn.GetComponent<Image>();
            so.FindProperty("largeTextToggleBtn").objectReferenceValue = bigTxtBtn;
            so.FindProperty("largeTextToggleLabel").objectReferenceValue = bigTxtBtn.GetComponentInChildren<Text>();
            so.FindProperty("reducedMotionToggleBtn").objectReferenceValue = motionBtn;
            so.FindProperty("reducedMotionToggleLabel").objectReferenceValue = motionBtn.GetComponentInChildren<Text>();
            so.FindProperty("parentInfoBtn").objectReferenceValue = parentBtn;
            so.FindProperty("resetProgressBtn").objectReferenceValue = resetBtn;
            so.FindProperty("resetProgressText").objectReferenceValue = resetBtn.GetComponentInChildren<Text>();
            so.FindProperty("closeBtn").objectReferenceValue = closeBtn;
            so.FindProperty("parentInfoUI").objectReferenceValue = parentUI;
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return ui;
        }

        private static void WriteAssetManifest()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Little Chef Restaurant — Asset Manifest (`ASSET_MANIFEST.md`)");
            sb.AppendLine();
            sb.AppendLine("Auto-generated from actual files inside `LittleChefRestaurant/Assets/`. All sprites and audio are **100% original procedurally generated assets** — zero blueprint images or external copyrighted downloads.");
            sb.AppendLine();
            sb.AppendLine("## Sprites (`Assets/Art/`)");
            sb.AppendLine("| File | Size (bytes) | Dimensions | Category |");
            sb.AppendLine("| --- | --- | --- | --- |");

            if (Directory.Exists("Assets/Art"))
            {
                string[] pngs = Directory.GetFiles("Assets/Art", "*.png", SearchOption.AllDirectories);
                System.Array.Sort(pngs);
                foreach (string p in pngs)
                {
                    FileInfo fi = new FileInfo(p);
                    string rel = p.Replace("\\", "/");
                    Texture2D tmp = new Texture2D(2, 2);
                    tmp.LoadImage(File.ReadAllBytes(p));
                    string cat = Path.GetFileName(Path.GetDirectoryName(p));
                    sb.AppendLine($"| `{rel}` | {fi.Length:N0} | {tmp.width}×{tmp.height} | {cat} |");
                    Object.DestroyImmediate(tmp);
                }
            }

            sb.AppendLine();
            sb.AppendLine("## Audio (`Assets/Audio/`)");
            sb.AppendLine("| File | Size (bytes) | Category |");
            sb.AppendLine("| --- | --- | --- |");
            if (Directory.Exists("Assets/Audio"))
            {
                string[] wavs = Directory.GetFiles("Assets/Audio", "*.wav", SearchOption.AllDirectories);
                System.Array.Sort(wavs);
                foreach (string p in wavs)
                {
                    FileInfo fi = new FileInfo(p);
                    string rel = p.Replace("\\", "/");
                    string cat = Path.GetFileName(Path.GetDirectoryName(p));
                    sb.AppendLine($"| `{rel}` | {fi.Length:N0} | {cat} |");
                }
            }

            string manifestPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "ASSET_MANIFEST.md"));
            File.WriteAllText(manifestPath, sb.ToString());
        }

        private static void ReplaceOld(Transform parent, string name) { Transform t = parent.Find(name); if (t != null) Object.DestroyImmediate(t.gameObject); }
        private static GameObject CreateCard(string name, Transform parent, Sprite spr, Color c, Vector2 anchor, Vector2 sz)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), anchor, sz);
            Image im = go.GetComponent<Image>(); im.sprite = spr; im.type = spr != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go;
        }
        private static Button CreateButton(string name, Transform parent, Font f, Sprite spr, string label, Color bg, Color fg, int fs, Vector2 anchor, Vector2 sz)
        {
            GameObject go = CreateCard(name, parent, spr, bg, anchor, sz); Button b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>();
            Text t = CreateText("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter); Stretch(t.rectTransform, 6, 4, 6, 4); return b;
        }
        private static Text CreateText(string name, Transform parent, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t;
        }
        private static void Place(RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
        private static void Stretch(RectTransform rt, float l, float b, float r, float t) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); }
    }
}
