using System.Collections.Generic;
using System.IO;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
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
    /// Automates Phase 5: Upgrade Shop (ONLY Better Stove, More Tables, Better Counter —
    /// NO oven, NO fridge!) and Decoration Mode with live preview + Confirm/Cancel, fully saved.
    /// </summary>
    public static class LittleChefPhase5Builder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftPurple = new Color(0.60f, 0.42f, 0.80f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);

        [MenuItem("Little Chef/Phase 5: Setup Upgrades & Decoration Mode", false, 50)]
        public static void BuildPhase5()
        {
            GenerateDecorSprites();
            CreateUpgradeAssets();
            CreateDecorationAssets();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            UpgradeRestaurantScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Little Chef Restaurant — Phase 5 built! Upgrade Shop (Stove/Tables/Counter ONLY) & Decoration Mode (Preview + Confirm/Cancel) are ready.");
        }

        private static void GenerateDecorSprites()
        {
            SaveSprite("Assets/Art/Kitchen/decor_plant.png", CreatePlantTexture(160, 200));
            SaveSprite("Assets/Art/Kitchen/decor_lights.png", CreateLightStripTexture(512, 64));
            SaveSprite("Assets/Art/UI/ui_icon_hamburger.png", CreateHamburgerIcon(128, 128));
            SaveSprite("Assets/Art/UI/ui_icon_shop.png", CreateShopIcon(160, 160));
            SaveSprite("Assets/Art/UI/ui_icon_decor.png", CreateDecorPaletteIcon(160, 160));
        }

        private static Texture2D CreateHamburgerIcon(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color line = Color.white;
            FillBox(t, w * 0.5f, h * 0.72f, 82f, 14f, line);
            FillBox(t, w * 0.5f, h * 0.50f, 82f, 14f, line);
            FillBox(t, w * 0.5f, h * 0.28f, 82f, 14f, line);
            t.Apply();
            return t;
        }

        private static Texture2D CreateShopIcon(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color outl = new Color(0.36f, 0.20f, 0.10f, 1f);
            Color wall = new Color(1f, 0.96f, 0.86f, 1f);
            Color win = new Color(0.56f, 0.84f, 0.98f, 1f);
            Color awningRed = new Color(0.92f, 0.28f, 0.26f, 1f);
            Color awningWhite = new Color(1f, 0.98f, 0.95f, 1f);
            Color door = new Color(0.76f, 0.48f, 0.24f, 1f);

            // Shop body
            FillBox(t, 80, 56, 114, 78, outl);
            FillBox(t, 80, 56, 102, 66, wall);
            // Window & door
            FillBox(t, 56, 56, 34, 34, win);
            FillBox(t, 106, 48, 28, 46, door);
            // Striped awning roof
            FillBox(t, 80, 108, 128, 34, outl);
            for (int i = 0; i < 5; i++)
            {
                Color stripe = (i % 2 == 0) ? awningRed : awningWhite;
                FillBox(t, 32 + i * 24, 108, 22, 26, stripe);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateDecorPaletteIcon(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color outl = new Color(0.42f, 0.26f, 0.14f, 1f);
            Color wood = new Color(0.94f, 0.78f, 0.52f, 1f);

            FillEllipse(t, 80, 80, 62, 50, outl);
            FillEllipse(t, 80, 80, 55, 43, wood);
            // Thumb hole
            FillEllipse(t, 108, 66, 11, 10, new Color(0, 0, 0, 0));
            // Colorful paint blobs
            FillEllipse(t, 52, 92, 12, 12, new Color(0.95f, 0.30f, 0.28f, 1f));
            FillEllipse(t, 78, 106, 12, 12, new Color(1f, 0.80f, 0.18f, 1f));
            FillEllipse(t, 106, 96, 11, 11, new Color(0.26f, 0.66f, 0.90f, 1f));
            FillEllipse(t, 54, 64, 12, 12, new Color(0.28f, 0.78f, 0.36f, 1f));
            FillEllipse(t, 80, 52, 11, 11, new Color(0.72f, 0.44f, 0.88f, 1f));
            t.Apply();
            return t;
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
                imp.SaveAndReimport();
            }
        }

        private static Texture2D CreatePlantTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color pot = new Color(0.82f, 0.44f, 0.24f, 1f);
            Color potRim = new Color(0.92f, 0.56f, 0.34f, 1f);
            Color leafDark = new Color(0.18f, 0.56f, 0.24f, 1f);
            Color leafBright = new Color(0.36f, 0.80f, 0.34f, 1f);

            FillEllipse(t, w * 0.5f, 132, 34, 48, leafDark);
            FillEllipse(t, w * 0.5f - 28, 120, 28, 36, leafBright);
            FillEllipse(t, w * 0.5f + 28, 120, 28, 36, leafBright);
            FillEllipse(t, w * 0.5f, 148, 22, 30, leafBright);
            FillBox(t, w * 0.5f, 44, 72, 68, pot);
            FillBox(t, w * 0.5f, 76, 86, 18, potRim);
            t.Apply();
            return t;
        }

        private static Texture2D CreateLightStripTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color wire = new Color(0.34f, 0.24f, 0.16f, 0.85f);
            Color bulb = new Color(1f, 0.90f, 0.48f, 1f);
            Color glow = new Color(1f, 0.96f, 0.72f, 0.55f);

            FillBox(t, w * 0.5f, 50, w, 5, wire);
            for (int x = 44; x < w; x += 84)
            {
                FillEllipse(t, x, 28, 22, 22, glow);
                FillEllipse(t, x, 28, 12, 14, bulb);
            }
            t.Apply();
            return t;
        }

        private static void FillBox(Texture2D t, float cx, float cy, float w, float h, Color c)
        {
            for (int y = Mathf.Max(0, (int)(cy - h * 0.5f)); y < Mathf.Min(t.height, (int)(cy + h * 0.5f)); y++)
                for (int x = Mathf.Max(0, (int)(cx - w * 0.5f)); x < Mathf.Min(t.width, (int)(cx + w * 0.5f)); x++)
                    t.SetPixel(x, y, c);
        }

        private static void FillEllipse(Texture2D t, float cx, float cy, float rx, float ry, Color c)
        {
            for (int y = Mathf.Max(0, (int)(cy - ry)); y < Mathf.Min(t.height, (int)(cy + ry)); y++)
                for (int x = Mathf.Max(0, (int)(cx - rx)); x < Mathf.Min(t.width, (int)(cx + rx)); x++)
                {
                    float d = ((x - cx) / rx) * ((x - cx) / rx) + ((y - cy) / ry) * ((y - cy) / ry);
                    if (d <= 1f) t.SetPixel(x, y, c);
                }
        }

        private static void CreateUpgradeAssets()
        {
            // OVERRIDE 3: ONLY Better Stove, More Tables, Better Counter. NO oven or fridge!
            UpsertUpgrade("Upgrade_BetterStove", "better_stove", "Better Stove", UpgradeType.BetterStove,
                new[] { 50, 120 }, new[] { "45% faster cooking!", "Super-fast Master Stove!" });

            UpsertUpgrade("Upgrade_MoreTables", "more_tables", "More Tables", UpgradeType.MoreTables,
                new[] { 60, 140 }, new[] { "+20s calmer customer patience!", "+40s patience & cozy VIP boost!" });

            UpsertUpgrade("Upgrade_BetterCounter", "better_counter", "Better Counter", UpgradeType.BetterCounter,
                new[] { 50, 110 }, new[] { "+3 Gold Coin tip per order!", "+6 Gold Coin tip & gold trim!" });
        }

        private static void CreateDecorationAssets()
        {
            UpsertDecor("Decor_WallCream", "wall_cream", "Warm Cream", DecorationSlot.Wall, 0, true, Color.white, "");
            UpsertDecor("Decor_WallMint", "wall_mint", "Mint Cafe", DecorationSlot.Wall, 40, false, new Color(0.84f, 0.98f, 0.90f, 1f), "");
            UpsertDecor("Decor_WallBerry", "wall_berry", "Berry Pink", DecorationSlot.Wall, 40, false, new Color(1f, 0.88f, 0.92f, 1f), "");
            UpsertDecor("Decor_WallSky", "wall_sky", "Sunny Sky", DecorationSlot.Wall, 45, false, new Color(0.86f, 0.94f, 1f, 1f), "");

            UpsertDecor("Decor_PlantGreen", "plant_green", "Cozy Plants", DecorationSlot.Plant, 35, false, Color.white, "");
            UpsertDecor("Decor_LightsGold", "lights_gold", "Fairy Lights", DecorationSlot.Light, 45, false, Color.white, "");

            UpsertDecor("Decor_CounterClassic", "counter_oak", "Oak Counter", DecorationSlot.KitchenLook, 0, true, Color.white, "");
            UpsertDecor("Decor_CounterGold", "counter_gold", "Golden Trim", DecorationSlot.KitchenLook, 55, false, new Color(1f, 0.94f, 0.72f, 1f), "");

            UpsertDecor("Decor_SignClassic", "sign_classic", "Little Chef", DecorationSlot.Sign, 0, true, WarmBrown, "Little Chef");
            UpsertDecor("Decor_SignMaster", "sign_master", "Master Diner", DecorationSlot.Sign, 50, false, new Color(0.80f, 0.36f, 0.06f, 1f), "Master Diner");
        }

        private static void UpgradeRestaurantScene()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            // Load ALL ScriptableObjects strictly AFTER OpenScene()!
            var upgrades = new List<UpgradeData>
            {
                AssetDatabase.LoadAssetAtPath<UpgradeData>("Assets/ScriptableObjects/Upgrades/Upgrade_BetterStove.asset"),
                AssetDatabase.LoadAssetAtPath<UpgradeData>("Assets/ScriptableObjects/Upgrades/Upgrade_MoreTables.asset"),
                AssetDatabase.LoadAssetAtPath<UpgradeData>("Assets/ScriptableObjects/Upgrades/Upgrade_BetterCounter.asset")
            };

            var decors = new List<DecorationData>
            {
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_WallCream.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_WallMint.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_WallBerry.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_WallSky.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_PlantGreen.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_LightsGold.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_CounterClassic.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_CounterGold.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_SignClassic.asset"),
                AssetDatabase.LoadAssetAtPath<DecorationData>("Assets/ScriptableObjects/Decorations/Decor_SignMaster.asset")
            };

            GameObject mgrRoot = GameObject.Find("Managers");
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            if (mgrRoot == null || canvasTr == null || safeRoot == null)
            {
                Debug.LogError("Restaurant scene missing Managers/RestaurantCanvas/SafeAreaRoot. Run Phase 3 & 4 builders first.");
                return;
            }

            EconomyManager economyMgr = mgrRoot.GetComponent<EconomyManager>();
            OrderManager orderMgr = mgrRoot.GetComponent<OrderManager>();
            CustomerManager customerMgr = mgrRoot.GetComponent<CustomerManager>();
            AchievementManager achMgr = mgrRoot.GetComponent<AchievementManager>();

            UpgradeManager upgradeMgr = mgrRoot.GetComponent<UpgradeManager>() ?? mgrRoot.AddComponent<UpgradeManager>();
            DecorationManager decorMgr = mgrRoot.GetComponent<DecorationManager>() ?? mgrRoot.AddComponent<DecorationManager>();

            // Scene Decoration Visual Props (idempotent)
            Image wallImg = canvasTr.Find("BackgroundWall")?.GetComponent<Image>();
            Image counterImg = safeRoot.Find("KitchenCounter")?.GetComponent<Image>();
            Transform dining = safeRoot.Find("DiningArea");

            Image plantL = EnsureDecorProp("DecorPlantLeft", safeRoot, "Assets/Art/Kitchen/decor_plant.png", new Vector2(0.06f, 0.69f), new Vector2(86f, 108f));
            Image plantR = EnsureDecorProp("DecorPlantRight", safeRoot, "Assets/Art/Kitchen/decor_plant.png", new Vector2(0.94f, 0.69f), new Vector2(86f, 108f));
            Image lights = EnsureDecorProp("DecorLights", safeRoot, "Assets/Art/Kitchen/decor_lights.png", new Vector2(0.50f, 0.855f), new Vector2(960f, 68f));
            plantL.gameObject.SetActive(false);
            plantR.gameObject.SetActive(false);
            lights.gameObject.SetActive(false);

            Transform oldSign = safeRoot.Find("RestaurantSign");
            if (oldSign != null) Object.DestroyImmediate(oldSign.gameObject);
            GameObject signObj = CreateCard("RestaurantSign", safeRoot, rounded, new Color(1f, 0.96f, 0.86f, 0.92f), new Vector2(0.50f, 0.856f), new Vector2(260f, 44f));
            Text signTxt = CreateText("SignText", signObj.transform, uiFont, "Little Chef", 24, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(signTxt.rectTransform, 8, 2, 8, 2);

            // Wire UpgradeManager
            StationController[] allStations = Object.FindObjectsByType<StationController>(FindObjectsInactive.Include);
            var stoveList = new List<StationController>(allStations);
            SeatController bonusSeat = dining != null ? dining.Find("Seat_2")?.GetComponent<SeatController>() : null;

            SerializedObject uSO = new SerializedObject(upgradeMgr);
            uSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            uSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            uSO.FindProperty("customerManager").objectReferenceValue = customerMgr;
            SetObjectList(uSO.FindProperty("stoveStations"), stoveList);
            uSO.FindProperty("counterImage").objectReferenceValue = counterImg;
            uSO.FindProperty("bonusSeat").objectReferenceValue = bonusSeat;
            SetObjectList(uSO.FindProperty("upgrades"), upgrades);
            uSO.ApplyModifiedPropertiesWithoutUndo();

            // Wire DecorationManager
            SerializedObject dSO = new SerializedObject(decorMgr);
            dSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            dSO.FindProperty("achievementManager").objectReferenceValue = achMgr;
            dSO.FindProperty("wallBackgroundImage").objectReferenceValue = wallImg;
            dSO.FindProperty("kitchenCounterImage").objectReferenceValue = counterImg;
            dSO.FindProperty("decorPlantLeft").objectReferenceValue = plantL;
            dSO.FindProperty("decorPlantRight").objectReferenceValue = plantR;
            dSO.FindProperty("decorLightStrip").objectReferenceValue = lights;
            dSO.FindProperty("restaurantSignText").objectReferenceValue = signTxt;
            SetObjectList(dSO.FindProperty("allDecorations"), decors);
            dSO.ApplyModifiedPropertiesWithoutUndo();

            // --- Compact 3-LINE HAMBURGER BUTTON opening Shop & Decor Drawer ---
            ReplaceOld(safeRoot, "ShopButton");
            ReplaceOld(safeRoot, "DecorButton");
            ReplaceOld(safeRoot, "QuickMenuButton");
            GameObject menuBtnObj = CreateCard("QuickMenuButton", safeRoot, rounded, SunnyOrange, new Vector2(0.895f, 0.892f), new Vector2(96f, 64f));
            Button quickMenuBtn = menuBtnObj.AddComponent<Button>();
            quickMenuBtn.targetGraphic = menuBtnObj.GetComponent<Image>();
            GameObject linesIcon = new GameObject("LinesIcon", typeof(RectTransform), typeof(Image));
            linesIcon.transform.SetParent(menuBtnObj.transform, false);
            Place(linesIcon.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(54f, 44f));
            Image linesImg = linesIcon.GetComponent<Image>();
            linesImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_icon_hamburger.png");
            linesImg.preserveAspect = true;
            linesImg.raycastTarget = false;

            // --- UPGRADE SHOP PANEL ---
            ReplaceOld(canvasTr, "UpgradeShopPanel");
            GameObject shopPanel = new GameObject("UpgradeShopPanel", typeof(RectTransform), typeof(Image));
            shopPanel.transform.SetParent(canvasTr, false);
            Stretch(shopPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            shopPanel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.65f);

            GameObject shopCard = CreateCard("ShopCard", shopPanel.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(920f, 980f));
            Text shopTitle = CreateText("Title", shopCard.transform, uiFont, "Upgrade Shop", 44, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(shopTitle.rectTransform, new Vector2(0.5f, 0.92f), new Vector2(700f, 70f));
            Text shopCoins = CreateText("CoinsText", shopCard.transform, uiFont, "Gold Coins: 0", 30, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleCenter);
            Place(shopCoins.rectTransform, new Vector2(0.5f, 0.855f), new Vector2(600f, 50f));
            Text shopFeedback = CreateText("FeedbackText", shopCard.transform, uiFont, "Spend Gold Coins to upgrade your kitchen!", 24, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(shopFeedback.rectTransform, new Vector2(0.5f, 0.79f), new Vector2(820f, 56f));

            var upgradeUI = shopPanel.AddComponent<UpgradeShopUI>();
            SerializedObject usSO = new SerializedObject(upgradeUI);
            usSO.FindProperty("upgradeManager").objectReferenceValue = upgradeMgr;
            usSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            usSO.FindProperty("panelRoot").objectReferenceValue = shopPanel;
            usSO.FindProperty("coinsText").objectReferenceValue = shopCoins;
            usSO.FindProperty("feedbackText").objectReferenceValue = shopFeedback;

            SerializedProperty cardsProp = usSO.FindProperty("cards");
            cardsProp.ClearArray();
            float[] cardYs = { 0.61f, 0.40f, 0.19f };
            for (int i = 0; i < upgrades.Count; i++)
            {
                GameObject row = CreateCard($"UpgradeRow_{i}", shopCard.transform, rounded, new Color(0.98f, 0.94f, 0.84f, 1f), new Vector2(0.5f, cardYs[i]), new Vector2(820f, 175f));
                Text tTitle = CreateText("Title", row.transform, uiFont, upgrades[i].displayName, 32, FontStyle.Bold, WarmBrown, TextAnchor.MiddleLeft);
                Place(tTitle.rectTransform, new Vector2(0.34f, 0.72f), new Vector2(460f, 50f));
                Text tLv = CreateText("Level", row.transform, uiFont, "Level 0 / 2", 24, FontStyle.Bold, SoftBlue, TextAnchor.MiddleLeft);
                Place(tLv.rectTransform, new Vector2(0.34f, 0.46f), new Vector2(460f, 40f));
                Text tEff = CreateText("Effect", row.transform, uiFont, "", 22, FontStyle.Normal, WarmBrown, TextAnchor.MiddleLeft);
                Place(tEff.rectTransform, new Vector2(0.34f, 0.20f), new Vector2(460f, 44f));
                Button buyBtn = CreateButton("BuyButton", row.transform, uiFont, rounded, "BUY", FreshGreen, Color.white, 28, new Vector2(0.80f, 0.50f), new Vector2(240f, 96f));

                cardsProp.InsertArrayElementAtIndex(i);
                SerializedProperty elem = cardsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("data").objectReferenceValue = upgrades[i];
                elem.FindPropertyRelative("titleText").objectReferenceValue = tTitle;
                elem.FindPropertyRelative("levelText").objectReferenceValue = tLv;
                elem.FindPropertyRelative("effectText").objectReferenceValue = tEff;
                elem.FindPropertyRelative("buyButton").objectReferenceValue = buyBtn;
                elem.FindPropertyRelative("buyButtonText").objectReferenceValue = buyBtn.GetComponentInChildren<Text>();
                elem.FindPropertyRelative("buyButtonImage").objectReferenceValue = buyBtn.GetComponent<Image>();
            }

            Button closeShop = CreateButton("CloseButton", shopCard.transform, uiFont, rounded, "Close", SoftBlue, Color.white, 30, new Vector2(0.5f, 0.06f), new Vector2(300f, 76f));
            usSO.FindProperty("closeButton").objectReferenceValue = closeShop;
            usSO.ApplyModifiedPropertiesWithoutUndo();
            shopPanel.SetActive(false);

            // --- DECORATION MODE DRAWER (Leaves Restaurant Visible Above!) ---
            ReplaceOld(canvasTr, "DecorationModePanel");
            GameObject decorPanel = new GameObject("DecorationModePanel", typeof(RectTransform), typeof(Image));
            decorPanel.transform.SetParent(canvasTr, false);
            RectTransform dpRt = decorPanel.GetComponent<RectTransform>();
            dpRt.anchorMin = new Vector2(0f, 0f);
            dpRt.anchorMax = new Vector2(1f, 0.48f);
            dpRt.offsetMin = Vector2.zero;
            dpRt.offsetMax = Vector2.zero;
            decorPanel.GetComponent<Image>().color = new Color(0.99f, 0.96f, 0.90f, 0.98f);

            Text dTitle = CreateText("Title", decorPanel.transform, uiFont, "Decorate (Live Preview!)", 34, FontStyle.Bold, WarmBrown, TextAnchor.MiddleLeft);
            Place(dTitle.rectTransform, new Vector2(0.36f, 0.91f), new Vector2(580f, 54f));
            Text dCoins = CreateText("CoinsText", decorPanel.transform, uiFont, "Coins: 0", 28, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleRight);
            Place(dCoins.rectTransform, new Vector2(0.80f, 0.91f), new Vector2(300f, 50f));
            Text dStatus = CreateText("StatusText", decorPanel.transform, uiFont, "Tap any style to PREVIEW live!", 23, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(dStatus.rectTransform, new Vector2(0.50f, 0.82f), new Vector2(980f, 44f));

            GameObject gridObj = new GameObject("DecorGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridObj.transform.SetParent(decorPanel.transform, false);
            Place(gridObj.GetComponent<RectTransform>(), new Vector2(0.5f, 0.47f), new Vector2(1010f, 500f));
            GridLayoutGroup grid = gridObj.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(480f, 84f);
            grid.spacing = new Vector2(20f, 12f);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;

            var decorUI = decorPanel.AddComponent<DecorationModeUI>();
            SerializedObject duSO = new SerializedObject(decorUI);
            duSO.FindProperty("decorationManager").objectReferenceValue = decorMgr;
            duSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            duSO.FindProperty("panelRoot").objectReferenceValue = decorPanel;
            duSO.FindProperty("coinsText").objectReferenceValue = dCoins;
            duSO.FindProperty("statusText").objectReferenceValue = dStatus;

            SerializedProperty optProp = duSO.FindProperty("options");
            optProp.ClearArray();
            for (int i = 0; i < decors.Count; i++)
            {
                GameObject btnObj = CreateCard($"DecorOpt_{i}", gridObj.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(480f, 84f));
                Button b = btnObj.AddComponent<Button>(); b.targetGraphic = btnObj.GetComponent<Image>();

                GameObject swObj = CreateCard("Swatch", btnObj.transform, rounded, decors[i].tintColor, new Vector2(0.11f, 0.5f), new Vector2(56f, 56f));
                Text lTxt = CreateText("Label", btnObj.transform, uiFont, decors[i].displayName, 24, FontStyle.Bold, WarmBrown, TextAnchor.MiddleLeft);
                Place(lTxt.rectTransform, new Vector2(0.47f, 0.5f), new Vector2(250f, 60f));
                Text pTxt = CreateText("Price", btnObj.transform, uiFont, decors[i].coinPrice > 0 ? $"{decors[i].coinPrice}" : "Owned", 24, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleRight);
                Place(pTxt.rectTransform, new Vector2(0.84f, 0.5f), new Vector2(120f, 60f));

                optProp.InsertArrayElementAtIndex(i);
                SerializedProperty elem = optProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("data").objectReferenceValue = decors[i];
                elem.FindPropertyRelative("optionButton").objectReferenceValue = b;
                elem.FindPropertyRelative("swatchImage").objectReferenceValue = swObj.GetComponent<Image>();
                elem.FindPropertyRelative("labelText").objectReferenceValue = lTxt;
                elem.FindPropertyRelative("priceText").objectReferenceValue = pTxt;
            }

            Button cancelBtn = CreateButton("CancelButton", decorPanel.transform, uiFont, rounded, "Cancel (0)", SunnyOrange, Color.white, 30, new Vector2(0.28f, 0.10f), new Vector2(360f, 92f));
            Button confirmBtn = CreateButton("ConfirmButton", decorPanel.transform, uiFont, rounded, "CONFIRM", FreshGreen, Color.white, 30, new Vector2(0.72f, 0.10f), new Vector2(390f, 92f));
            duSO.FindProperty("cancelButton").objectReferenceValue = cancelBtn;
            duSO.FindProperty("confirmButton").objectReferenceValue = confirmBtn;
            duSO.FindProperty("confirmButtonText").objectReferenceValue = confirmBtn.GetComponentInChildren<Text>();
            duSO.FindProperty("confirmButtonImage").objectReferenceValue = confirmBtn.GetComponent<Image>();
            duSO.ApplyModifiedPropertiesWithoutUndo();
            decorPanel.SetActive(false);

            // --- QUICK MENU DRAWER (Shop + Decor with crisp icons!) ---
            ReplaceOld(canvasTr, "QuickMenuPanel");
            GameObject qmPanel = new GameObject("QuickMenuPanel", typeof(RectTransform), typeof(Image));
            qmPanel.transform.SetParent(canvasTr, false);
            Stretch(qmPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            qmPanel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.52f);

            GameObject qmCard = CreateCard("QuickMenuCard", qmPanel.transform, rounded, CreamCard, new Vector2(0.50f, 0.62f), new Vector2(640f, 500f));
            Text qmTitle = CreateText("Title", qmCard.transform, uiFont, "Restaurant Menu", 36, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(qmTitle.rectTransform, new Vector2(0.5f, 0.88f), new Vector2(540f, 60f));

            Button shopBtn = CreateIconButton("MenuShopButton", qmCard.transform, uiFont, rounded,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_icon_shop.png"),
                "Upgrade Shop", SunnyOrange, Color.white, new Vector2(0.5f, 0.62f), new Vector2(540f, 128f));

            Button decorBtn = CreateIconButton("MenuDecorButton", qmCard.transform, uiFont, rounded,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_icon_decor.png"),
                "Decorate Mode", SoftPurple, Color.white, new Vector2(0.5f, 0.34f), new Vector2(540f, 128f));

            Button closeQm = CreateButton("CloseQuickMenu", qmCard.transform, uiFont, rounded, "Close", SoftBlue, Color.white, 28, new Vector2(0.5f, 0.11f), new Vector2(280f, 74f));

            QuickMenuUI qmUI = qmPanel.AddComponent<QuickMenuUI>();
            SerializedObject qmSO = new SerializedObject(qmUI);
            qmSO.FindProperty("panelRoot").objectReferenceValue = qmPanel;
            qmSO.FindProperty("shopButton").objectReferenceValue = shopBtn;
            qmSO.FindProperty("decorButton").objectReferenceValue = decorBtn;
            qmSO.FindProperty("closeButton").objectReferenceValue = closeQm;
            qmSO.FindProperty("upgradeShopUI").objectReferenceValue = upgradeUI;
            qmSO.FindProperty("decorationModeUI").objectReferenceValue = decorUI;
            qmSO.ApplyModifiedPropertiesWithoutUndo();

            UnityEditor.Events.UnityEventTools.AddPersistentListener(quickMenuBtn.onClick, qmUI.Toggle);
            qmPanel.SetActive(false);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static Button CreateIconButton(string name, Transform parent, Font f, Sprite bgSpr, Sprite iconSpr, string label, Color bg, Color fg, Vector2 anchor, Vector2 sz)
        {
            GameObject go = CreateCard(name, parent, bgSpr, bg, anchor, sz);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();

            GameObject icObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            icObj.transform.SetParent(go.transform, false);
            Place(icObj.GetComponent<RectTransform>(), new Vector2(0.16f, 0.5f), new Vector2(88f, 88f));
            Image icImg = icObj.GetComponent<Image>();
            icImg.sprite = iconSpr;
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;

            Text t = CreateText("Label", go.transform, f, label, 34, FontStyle.Bold, fg, TextAnchor.MiddleLeft);
            Place(t.rectTransform, new Vector2(0.58f, 0.5f), new Vector2(360f, 80f));
            return btn;
        }

        private static Image EnsureDecorProp(string name, Transform parent, string spritePath, Vector2 anchor, Vector2 sz)
        {
            Transform ex = parent.Find(name);
            if (ex != null) Object.DestroyImmediate(ex.gameObject);
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), anchor, sz);
            Image img = go.GetComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private static void ReplaceOld(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        private static void UpsertUpgrade(string file, string id, string title, UpgradeType type, int[] prices, string[] effects)
        {
            string p = $"Assets/ScriptableObjects/Upgrades/{file}.asset";
            UpgradeData a = AssetDatabase.LoadAssetAtPath<UpgradeData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<UpgradeData>(); AssetDatabase.CreateAsset(a, p); }
            a.upgradeId = id; a.displayName = title; a.upgradeType = type;
            a.maxLevel = prices.Length; a.levelPrices = prices; a.levelEffectDescriptions = effects;
            EditorUtility.SetDirty(a);
        }

        private static void UpsertDecor(string file, string id, string title, DecorationSlot slot, int price, bool owned, Color tint, string signText)
        {
            string p = $"Assets/ScriptableObjects/Decorations/{file}.asset";
            DecorationData a = AssetDatabase.LoadAssetAtPath<DecorationData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<DecorationData>(); AssetDatabase.CreateAsset(a, p); }
            a.decorationId = id; a.displayName = title; a.slot = slot;
            a.coinPrice = price; a.isDefaultOwned = owned; a.tintColor = tint; a.optionalSignText = signText;
            EditorUtility.SetDirty(a);
        }

        private static void SetObjectList<T>(SerializedProperty prop, List<T> items) where T : Object
        {
            prop.ClearArray();
            for (int i = 0; i < items.Count; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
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
