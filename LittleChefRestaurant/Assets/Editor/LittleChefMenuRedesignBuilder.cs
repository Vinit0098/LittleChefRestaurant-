using System.IO;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Upgrades MainMenu.unity into a polished, cohesive, App-Store-ready welcome screen:
    /// - Striped scalloped cafe awning + glowing fairy lights
    /// - Shadowed golden-bordered title crest with food accents
    /// - Cozy restaurant stage with Chef, Benny Bear, Coco Bunny, Max Fox & counter dishes
    /// - Sleek top Gold Coin pill badge
    /// - Tactile 3D-feel button hierarchy (CONTINUE / PLAY / Settings / Parents & Privacy)
    /// </summary>
    public static class LittleChefMenuRedesignBuilder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";

        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color GoldTrim = new Color(0.96f, 0.72f, 0.20f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.54f, 0.14f, 1f);
        private static readonly Color OrangeShadow = new Color(0.74f, 0.36f, 0.06f, 1f);
        private static readonly Color FreshGreen = new Color(0.22f, 0.74f, 0.34f, 1f);
        private static readonly Color GreenShadow = new Color(0.12f, 0.50f, 0.20f, 1f);
        private static readonly Color SoftBlue = new Color(0.24f, 0.58f, 0.86f, 1f);
        private static readonly Color BlueShadow = new Color(0.13f, 0.38f, 0.62f, 1f);
        private static readonly Color SoftShadow = new Color(0.18f, 0.10f, 0.04f, 0.22f);

        [MenuItem("Little Chef/Polish: Redesign Welcome & Main Menu", false, 80)]
        public static void RedesignMainMenu()
        {
            GenerateMenuArt();
            BuildPolishedMainMenuScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Little Chef Restaurant — Welcome & Main Menu redesigned! Press Play to admire it!");
        }

        private static void GenerateMenuArt()
        {
            SaveSprite("Assets/Art/Backgrounds/bg_menu_awning.png", CreateAwningTexture(540, 140));
            SaveSprite("Assets/Art/Backgrounds/bg_menu_floor.png", CreateCheckeredFloorTexture(540, 260));
            SaveSprite("Assets/Art/Backgrounds/bg_menu_backdrop.png", CreateWarmMenuBackdrop(540, 960));
            AssetDatabase.Refresh();
        }

        private static void SaveSprite(string path, Texture2D tex)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 100f;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.filterMode = FilterMode.Bilinear;
                imp.maxTextureSize = 512;
                TextureImporterPlatformSettings android = imp.GetPlatformTextureSettings("Android");
                android.overridden = true;
                android.name = "Android";
                android.maxTextureSize = 512;
                android.format = TextureImporterFormat.ASTC_6x6;
                imp.SetPlatformTextureSettings(android);
                imp.SaveAndReimport();
            }
        }

        private static Texture2D CreateWarmMenuBackdrop(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color topCream = new Color(1f, 0.96f, 0.87f, 1f);
            Color botPeach = new Color(0.99f, 0.88f, 0.71f, 1f);
            Color stripeTint = new Color(0.98f, 0.90f, 0.74f, 1f);

            for (int y = 0; y < h; y++)
            {
                float grad = y / (float)h;
                Color baseCol = Color.Lerp(botPeach, topCream, grad);
                for (int x = 0; x < w; x++)
                {
                    bool stripe = ((x / 45) % 2) == 0;
                    Color c = stripe ? Color.Lerp(baseCol, stripeTint, 0.42f) : baseCol;
                    t.SetPixel(x, y, c);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateAwningTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color red = new Color(0.89f, 0.27f, 0.23f, 1f);
            Color redDark = new Color(0.72f, 0.18f, 0.15f, 1f);
            Color cream = new Color(1f, 0.97f, 0.90f, 1f);
            Color creamDark = new Color(0.93f, 0.88f, 0.78f, 1f);
            Color shadow = new Color(0.18f, 0.10f, 0.04f, 0.20f);

            const int stripes = 9;
            float stripeW = w / (float)stripes;
            float scallopR = stripeW * 0.5f;
            float scallopCenterY = 38f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = Mathf.Clamp((int)(x / stripeW), 0, stripes - 1);
                    float localX = (idx + 0.5f) * stripeW;
                    float dx = x - localX;
                    float dy = y - scallopCenterY;
                    bool inScallop = (y >= scallopCenterY) || (dx * dx + dy * dy <= scallopR * scallopR);

                    if (inScallop)
                    {
                        bool isRed = (idx % 2) == 0;
                        bool lower = y < 44;
                        t.SetPixel(x, y, isRed ? (lower ? redDark : red) : (lower ? creamDark : cream));
                    }
                    else if (y >= scallopCenterY - scallopR - 14f)
                    {
                        float d2 = dx * dx + (y - (scallopCenterY - 12f)) * (y - (scallopCenterY - 12f));
                        if (d2 <= scallopR * scallopR) t.SetPixel(x, y, shadow);
                    }
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateCheckeredFloorTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color woodA = new Color(0.84f, 0.62f, 0.39f, 1f);
            Color woodB = new Color(0.79f, 0.56f, 0.33f, 1f);
            Color trim = new Color(0.56f, 0.34f, 0.16f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (y > h - 10) t.SetPixel(x, y, trim);
                    else
                    {
                        bool alt = (((x / 54) + (y / 44)) % 2) == 0;
                        t.SetPixel(x, y, alt ? woodA : woodB);
                    }
                }
            }
            t.Apply();
            return t;
        }

        private static void BuildPolishedMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(1f, 0.94f, 0.82f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            camObj.AddComponent<AudioListener>();

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

            // Persistent SaveManager + AppLifecycleHandler + AudioManager
            GameObject smGo = new GameObject("SaveManager");
            smGo.AddComponent<SaveManager>();
            smGo.AddComponent<AppLifecycleHandler>();
            EnsureAudioManager();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);

            Sprite rounded = LoadSpr("Assets/Art/UI/ui_rounded_rect.png");
            Sprite backdrop = LoadSpr("Assets/Art/Backgrounds/bg_menu_backdrop.png");
            Sprite awning = LoadSpr("Assets/Art/Backgrounds/bg_menu_awning.png");
            Sprite lights = LoadSpr("Assets/Art/Kitchen/decor_lights.png");
            Sprite floor = LoadSpr("Assets/Art/Backgrounds/bg_menu_floor.png");
            Sprite counter = LoadSpr("Assets/Art/Kitchen/station_counter.png");
            Sprite coinSpr = LoadSpr("Assets/Art/UI/ui_coin.png");
            Sprite starSpr = LoadSpr("Assets/Art/UI/ui_star_filled.png");
            Sprite chefSpr = LoadSpr("Assets/Art/Characters/chef_idle.png");
            Sprite bearSpr = LoadSpr("Assets/Art/Characters/customer_benny_bear_happy.png");
            Sprite bunnySpr = LoadSpr("Assets/Art/Characters/customer_coco_bunny_happy.png");
            Sprite foxSpr = LoadSpr("Assets/Art/Characters/customer_max_fox_happy.png");
            Sprite burgerSpr = LoadSpr("Assets/Art/Food/food_burger.png");
            Sprite friesSpr = LoadSpr("Assets/Art/Food/food_fries.png");
            Sprite lemonSpr = LoadSpr("Assets/Art/Food/food_lemonade.png");
            Sprite plantSpr = LoadSpr("Assets/Art/Kitchen/decor_plant.png");

            GameObject canvasObj = new GameObject("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(ResponsiveCanvasScaler));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            // Full-bleed cozy backdrop & lower floor
            FullBleedImg("BackgroundWall", canvasObj.transform, backdrop, Color.white);
            GameObject floorObj = UI("MenuFloor", canvasObj.transform);
            RectTransform flRt = floorObj.GetComponent<RectTransform>();
            flRt.anchorMin = new Vector2(0f, 0f);
            flRt.anchorMax = new Vector2(1f, 0.39f);
            flRt.offsetMin = Vector2.zero;
            flRt.offsetMax = Vector2.zero;
            floorObj.AddComponent<Image>().sprite = floor;

            // Full-bleed Cafe Awning across top edge
            GameObject awnObj = UI("CafeAwning", canvasObj.transform);
            RectTransform awRt = awnObj.GetComponent<RectTransform>();
            awRt.anchorMin = new Vector2(0f, 0.875f);
            awRt.anchorMax = new Vector2(1f, 1f);
            awRt.offsetMin = Vector2.zero;
            awRt.offsetMax = Vector2.zero;
            Image awImg = awnObj.AddComponent<Image>();
            awImg.sprite = awning;
            awImg.raycastTarget = false;

            // SafeAreaRoot holds all interactive UI & hero stage
            GameObject safeRoot = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaFitter));
            safeRoot.transform.SetParent(canvasObj.transform, false);
            Stretch(safeRoot.GetComponent<RectTransform>(), 0, 0, 0, 0);

            // Fairy lights draped beneath awning
            Img("FairyLights", safeRoot.transform, lights, new Vector2(0.5f, 0.865f), new Vector2(1060f, 76f));

            // Sleek Top Gold Coin Pill Badge
            GameObject coinPill = CardWithShadow("SavedCoinsBadge", safeRoot.transform, rounded, CreamCard, SoftShadow, new Vector2(0.24f, 0.822f), new Vector2(360f, 78f), 6f);
            Img("CoinIcon", coinPill.transform, coinSpr, new Vector2(0.16f, 0.5f), new Vector2(54f, 54f));
            Text savedCoinsTxt = Txt("SavedCoinsText", coinPill.transform, uiFont, "0", 34, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleLeft);
            savedCoinsTxt.rectTransform.anchorMin = new Vector2(0.32f, 0f);
            savedCoinsTxt.rectTransform.anchorMax = new Vector2(0.94f, 1f);
            savedCoinsTxt.rectTransform.offsetMin = Vector2.zero;
            savedCoinsTxt.rectTransform.offsetMax = Vector2.zero;

            // --- HERO TITLE CREST (Floating) ---
            GameObject crestRoot = UI("LogoCrest", safeRoot.transform);
            Place(crestRoot.GetComponent<RectTransform>(), new Vector2(0.50f, 0.705f), new Vector2(900f, 290f));
            Card("CrestShadow", crestRoot.transform, rounded, SoftShadow, new Vector2(0.5f, 0.46f), new Vector2(900f, 286f));
            Card("CrestBorder", crestRoot.transform, rounded, GoldTrim, new Vector2(0.5f, 0.50f), new Vector2(900f, 286f));
            GameObject crestFace = Card("CrestInner", crestRoot.transform, rounded, CreamCard, new Vector2(0.5f, 0.50f), new Vector2(874f, 260f));

            Img("StarLeft", crestFace.transform, starSpr, new Vector2(0.10f, 0.72f), new Vector2(68f, 68f));
            Img("StarRight", crestFace.transform, starSpr, new Vector2(0.90f, 0.72f), new Vector2(68f, 68f));

            Text title = Txt("TitleText", crestFace.transform, uiFont, "Little Chef\nRestaurant", 76, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.60f), new Vector2(720f, 178f));

            GameObject tagPill = Card("TaglinePill", crestFace.transform, rounded, SunnyOrange, new Vector2(0.5f, 0.14f), new Vector2(760f, 52f));
            Txt("TaglineText", tagPill.transform, uiFont, "Cook. Serve. Upgrade. Become a Master Chef!", 25, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter)
                .rectTransform.SetRectStretch(8, 2, 8, 2);

            // --- COZY RESTAURANT SHOWCASE STAGE ---
            Img("PlantLeft", safeRoot.transform, plantSpr, new Vector2(0.08f, 0.435f), new Vector2(105f, 130f));
            Img("PlantRight", safeRoot.transform, plantSpr, new Vector2(0.92f, 0.435f), new Vector2(105f, 130f));

            Img("BunnyFriend", safeRoot.transform, bunnySpr, new Vector2(0.19f, 0.475f), new Vector2(195f, 195f));
            Img("FoxFriend", safeRoot.transform, foxSpr, new Vector2(0.81f, 0.475f), new Vector2(195f, 195f));
            Img("BennyFriend", safeRoot.transform, bearSpr, new Vector2(0.64f, 0.495f), new Vector2(230f, 230f));
            Img("ChefHero", safeRoot.transform, chefSpr, new Vector2(0.38f, 0.505f), new Vector2(245f, 245f));

            // Wooden counter grounding all 4 smiling characters cleanly!
            GameObject counterBar = UI("ShowcaseCounter", safeRoot.transform);
            RectTransform cRt = counterBar.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 0.388f);
            cRt.anchorMax = new Vector2(1f, 0.388f);
            cRt.sizeDelta = new Vector2(0f, 96f);
            counterBar.AddComponent<Image>().sprite = counter;

            // Signature World 1 trio sitting neatly right on top of the counter!
            Img("DishFries", safeRoot.transform, friesSpr, new Vector2(0.27f, 0.425f), new Vector2(118f, 118f));
            Img("DishBurger", safeRoot.transform, burgerSpr, new Vector2(0.50f, 0.428f), new Vector2(142f, 142f));
            Img("DishLemonade", safeRoot.transform, lemonSpr, new Vector2(0.73f, 0.428f), new Vector2(124f, 124f));

            // --- TACTILE 3D-FEEL ACTION BUTTONS ---
            Button contBtn = TactileButton("ContinueButton", safeRoot.transform, uiFont, rounded, "CONTINUE (Lv 1)", FreshGreen, GreenShadow, Color.white, 40, new Vector2(0.5f, 0.285f), new Vector2(640f, 124f));
            Button playBtn = TactileButton("PlayButton", safeRoot.transform, uiFont, rounded, "PLAY", SunnyOrange, OrangeShadow, Color.white, 42, new Vector2(0.5f, 0.185f), new Vector2(540f, 108f));

            Button settingsBtn = TactileButton("SettingsButton", safeRoot.transform, uiFont, rounded, "Settings", SoftBlue, BlueShadow, Color.white, 28, new Vector2(0.28f, 0.095f), new Vector2(310f, 80f));
            Button parentBtn = TactileButton("ParentInfoButton", safeRoot.transform, uiFont, rounded, "Parents / Privacy", SunnyOrange, OrangeShadow, Color.white, 25, new Vector2(0.72f, 0.095f), new Vector2(340f, 80f));

            // Soft offline trust badge pill
            GameObject badge = Card("OfflineTrustBadge", safeRoot.transform, rounded, new Color(1f, 0.96f, 0.88f, 0.90f), new Vector2(0.5f, 0.032f), new Vector2(680f, 46f));
            Txt("OfflineText", badge.transform, uiFont, "100% Offline  •  Zero Ads  •  Kid-Safe", 23, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter)
                .rectTransform.SetRectStretch(8, 2, 8, 2);

            // Settings & Parent Info panels
            ParentInfoUI parentUI = BuildParentInfoPanel(canvasObj.transform, uiFont, rounded);
            SettingsUI settingsUI = BuildSettingsPanel(canvasObj.transform, uiFont, rounded, parentUI);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(settingsBtn.onClick, settingsUI.Open);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(parentBtn.onClick, parentUI.Open);

            // Wire MainMenuUI
            MainMenuUI menuUI = canvasObj.AddComponent<MainMenuUI>();
            SerializedObject mSO = new SerializedObject(menuUI);
            mSO.FindProperty("playButton").objectReferenceValue = playBtn;
            mSO.FindProperty("continueButton").objectReferenceValue = contBtn;
            mSO.FindProperty("continueButtonText").objectReferenceValue = contBtn.GetComponentInChildren<Text>();
            mSO.FindProperty("savedCoinsText").objectReferenceValue = savedCoinsTxt;
            mSO.FindProperty("logoRect").objectReferenceValue = crestRoot.GetComponent<RectTransform>();
            mSO.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void EnsureAudioManager()
        {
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
            GameObject panel = FullBleedImg("ParentInfoPanel", canvasTr, null, new Color(0.14f, 0.10f, 0.06f, 0.70f));
            GameObject card = Card("ParentCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(860f, 760f));
            Txt("Title", card.transform, f, "Parent Info & Child Safety", 38, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter)
                .rectTransform.SetAnchorRect(new Vector2(0.5f, 0.87f), new Vector2(780f, 70f));
            Txt("Body", card.transform, f,
                "Little Chef Restaurant is built for kids ages 6–12:\n\n" +
                "• 100% Offline — no accounts or internet needed\n" +
                "• Zero Ads — never interrupts play\n" +
                "• Zero In-App Purchases — Gold Coins earned by playing\n" +
                "• Zero Analytics or Data Collection\n" +
                "• Forgiving, calm pacing with no harsh fail states",
                27, FontStyle.Normal, WarmEspresso, TextAnchor.MiddleLeft)
                .rectTransform.SetAnchorRect(new Vector2(0.5f, 0.48f), new Vector2(740f, 430f));
            Button closeBtn = TactileButton("CloseButton", card.transform, f, spr, "Close", FreshGreen, GreenShadow, Color.white, 30, new Vector2(0.5f, 0.11f), new Vector2(300f, 84f));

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
            GameObject panel = FullBleedImg("SettingsPanel", canvasTr, null, new Color(0.14f, 0.10f, 0.06f, 0.68f));
            GameObject card = Card("SettingsCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(820f, 860f));
            Txt("Title", card.transform, f, "Settings", 42, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter)
                .rectTransform.SetAnchorRect(new Vector2(0.5f, 0.90f), new Vector2(600f, 66f));

            Button musicBtn = TactileButton("MusicBtn", card.transform, f, spr, "Music: ON", FreshGreen, GreenShadow, Color.white, 30, new Vector2(0.5f, 0.74f), new Vector2(580f, 86f));
            Button sfxBtn = TactileButton("SfxBtn", card.transform, f, spr, "Sound SFX: ON", FreshGreen, GreenShadow, Color.white, 30, new Vector2(0.5f, 0.61f), new Vector2(580f, 86f));
            Button bigTxtBtn = TactileButton("LargeTextBtn", card.transform, f, spr, "Large Text: OFF", SoftBlue, BlueShadow, Color.white, 28, new Vector2(0.5f, 0.48f), new Vector2(580f, 78f));
            Button motionBtn = TactileButton("MotionBtn", card.transform, f, spr, "Reduced Motion: OFF", SoftBlue, BlueShadow, Color.white, 28, new Vector2(0.5f, 0.36f), new Vector2(580f, 78f));
            Button parentBtn = TactileButton("ParentBtn", card.transform, f, spr, "Parent Info / Privacy", SunnyOrange, OrangeShadow, Color.white, 28, new Vector2(0.5f, 0.24f), new Vector2(580f, 78f));
            Button resetBtn = TactileButton("ResetBtn", card.transform, f, spr, "Reset All Progress", new Color(0.84f, 0.34f, 0.28f, 1f), new Color(0.60f, 0.20f, 0.16f, 1f), Color.white, 26, new Vector2(0.5f, 0.13f), new Vector2(520f, 68f));
            Button closeBtn = TactileButton("CloseBtn", card.transform, f, spr, "Close", WarmEspresso, SoftShadow, Color.white, 28, new Vector2(0.5f, 0.045f), new Vector2(280f, 64f));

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

        private static GameObject CardWithShadow(string name, Transform parent, Sprite spr, Color fill, Color shadow, Vector2 anchor, Vector2 sz, float drop)
        {
            GameObject wrap = UI(name, parent);
            Place(wrap.GetComponent<RectTransform>(), anchor, sz);
            GameObject sh = Card("Shadow", wrap.transform, spr, shadow, new Vector2(0.5f, 0.5f), sz);
            sh.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -drop);
            GameObject face = Card("Face", wrap.transform, spr, fill, new Vector2(0.5f, 0.5f), sz);
            return face;
        }

        private static Button TactileButton(string name, Transform parent, Font f, Sprite spr, string label, Color bg, Color rim, Color fg, int fs, Vector2 anchor, Vector2 sz)
        {
            GameObject wrap = UI(name + "_Wrap", parent);
            Place(wrap.GetComponent<RectTransform>(), anchor, sz);

            GameObject bottom = Card("ShadowRim", wrap.transform, spr, rim, new Vector2(0.5f, 0.5f), sz);
            bottom.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -8f);

            GameObject btnObj = Card(name, wrap.transform, spr, bg, new Vector2(0.5f, 0.5f), sz);
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = btnObj.GetComponent<Image>();

            Text t = Txt("Label", btnObj.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter);
            t.rectTransform.SetRectStretch(10, 4, 10, 4);
            return btn;
        }

        private static Sprite LoadSpr(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
        private static GameObject UI(string n, Transform p) { var go = new GameObject(n, typeof(RectTransform)); go.transform.SetParent(p, false); return go; }
        private static GameObject FullBleedImg(string n, Transform p, Sprite s, Color c) { var go = UI(n, p); Stretch(go.GetComponent<RectTransform>(), 0, 0, 0, 0); var im = go.AddComponent<Image>(); im.sprite = s; im.color = c; return go; }
        private static GameObject Img(string n, Transform p, Sprite s, Vector2 a, Vector2 sz) { var go = UI(n, p); Place(go.GetComponent<RectTransform>(), a, sz); var im = go.AddComponent<Image>(); im.sprite = s; im.preserveAspect = true; im.raycastTarget = false; return go; }
        private static GameObject Card(string n, Transform p, Sprite s, Color c, Vector2 a, Vector2 sz) { var go = UI(n, p); Place(go.GetComponent<RectTransform>(), a, sz); var im = go.AddComponent<Image>(); im.sprite = s; im.type = s != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go; }
        private static Text Txt(string n, Transform p, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al) { var go = UI(n, p); var t = go.AddComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t; }
        private static void Place(RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
        private static void Stretch(RectTransform rt, float l, float b, float r, float t) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); }
        private static void SetRectStretch(this RectTransform rt, float l, float b, float r, float t) => Stretch(rt, l, b, r, t);
        private static void SetAnchorRect(this RectTransform rt, Vector2 a, Vector2 sz) => Place(rt, a, sz);
    }
}
