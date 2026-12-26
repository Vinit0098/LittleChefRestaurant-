using System.Collections.Generic;
using System.IO;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Automates Phase 4: generates star sprites, Levels 1-5 (with Level 1 tutorial and
    /// Level 5 "Busy Lunch" = 8 customers / 100 coins), 5 Achievements (100 coins each),
    /// and upgrades MainMenu.unity & Restaurant.unity with SaveManager, AppLifecycleHandler,
    /// LevelProgress badge, TutorialOverlayUI, and LevelResultUI.
    /// </summary>
    public static class LittleChefPhase4Builder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);

        [MenuItem("Little Chef/Phase 4: Setup Levels 1-5, Results & Save", false, 40)]
        public static void BuildPhase4()
        {
            GenerateStarSprites();
            CreateLevels1To5();
            Create5Achievements();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            UpgradeMainMenuScene();
            UpgradeRestaurantScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Debug.Log("Little Chef Restaurant — Phase 4 built! Levels 1-5, Tutorial, Results, Achievements & Offline Save are ready.");
        }

        private static void GenerateStarSprites()
        {
            SaveStar("Assets/Art/UI/ui_star_filled.png", new Color(1f, 0.82f, 0.18f, 1f), new Color(0.76f, 0.48f, 0.04f, 1f));
            SaveStar("Assets/Art/UI/ui_star_empty.png", new Color(0.88f, 0.85f, 0.78f, 1f), new Color(0.68f, 0.64f, 0.58f, 1f));
        }

        private static void SaveStar(string path, Color fill, Color outline)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            const int size = 192;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.SetPixels32(new Color32[size * size]);

            float cx = size * 0.5f;
            float cy = size * 0.48f;
            Vector2[] outerPts = BuildStarPoly(cx, cy, 80f, 34f);
            Vector2[] innerPts = BuildStarPoly(cx, cy, 70f, 28f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (InPoly(x + 0.5f, y + 0.5f, innerPts)) tex.SetPixel(x, y, fill);
                    else if (InPoly(x + 0.5f, y + 0.5f, outerPts)) tex.SetPixel(x, y, outline);
                }
            }

            tex.Apply();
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

        private static Vector2[] BuildStarPoly(float cx, float cy, float outerR, float innerR)
        {
            Vector2[] pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? outerR : innerR;
                pts[i] = new Vector2(cx + Mathf.Cos(ang) * r, cy + Mathf.Sin(ang) * r);
            }
            return pts;
        }

        private static bool InPoly(float px, float py, Vector2[] pts)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                bool hit = ((pts[i].y > py) != (pts[j].y > py)) &&
                    (px < (pts[j].x - pts[i].x) * (py - pts[i].y) / (pts[j].y - pts[i].y + 0.0001f) + pts[i].x);
                if (hit) inside = !inside;
            }
            return inside;
        }

        private static void CreateLevels1To5()
        {
            RecipeData rBurger = LoadRec("Recipe_Burger");
            RecipeData rCheeseburger = LoadRec("Recipe_Cheeseburger");
            RecipeData rFries = LoadRec("Recipe_Fries");
            RecipeData rSandwich = LoadRec("Recipe_Sandwich");
            RecipeData rHotDog = LoadRec("Recipe_HotDog");
            RecipeData rLemonade = LoadRec("Recipe_Lemonade");
            RecipeData rComboClassic = LoadRec("Recipe_ComboClassic");

            CustomerData cBenny = LoadCust("Customer_BennyBear");
            CustomerData cCoco = LoadCust("Customer_CocoBunny");
            CustomerData cMax = LoadCust("Customer_MaxFox");
            CustomerData cMimi = LoadCust("Customer_MimiCat");
            CustomerData cOliver = LoadCust("Customer_OliverPanda");
            CustomerData cLeo = LoadCust("Customer_LeoLion");

            var allCust = new List<CustomerData> { cBenny, cCoco, cMax, cMimi, cOliver, cLeo };

            UpsertLevel(1, "First Burger", 2, 50, 1, true,
                new List<RecipeData> { rBurger },
                new List<CustomerData> { cBenny, cOliver }, null);

            UpsertLevel(2, "Burger Friends", 4, 60, 2, false,
                new List<RecipeData> { rBurger },
                new List<CustomerData> { cBenny, cCoco, cOliver, cLeo }, rCheeseburger);

            UpsertLevel(3, "Grill & Chill", 5, 70, 2, false,
                new List<RecipeData> { rBurger, rCheeseburger },
                allCust, rFries);

            UpsertLevel(4, "Combo Time", 6, 80, 3, false,
                new List<RecipeData> { rBurger, rFries, rLemonade, rComboClassic },
                allCust, rSandwich);

            UpsertLevel(5, "Busy Lunch", 8, 100, 3, false,
                new List<RecipeData> { rBurger, rCheeseburger, rFries, rSandwich, rHotDog, rLemonade, rComboClassic },
                allCust, rHotDog);
        }

        private static void Create5Achievements()
        {
            Sprite star = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_star_filled.png");
            UpsertAchievement("Achievement_FirstBurger", "first_burger", "First Burger", "Serve your first Burger!", AchievementMetricType.BurgersServed, 1, 100, star);
            UpsertAchievement("Achievement_Happy10", "happy_10", "10 Happy Customers", "Make 10 customers leave happy!", AchievementMetricType.HappyCustomers, 10, 100, star);
            UpsertAchievement("Achievement_Meals100", "meals_100", "100 Meals Served", "Serve 100 delicious meals!", AchievementMetricType.TotalMealsServed, 100, 100, star);
            UpsertAchievement("Achievement_Decorator", "decorator", "Restaurant Decorator", "Apply your first decoration!", AchievementMetricType.DecorationsApplied, 1, 100, star);
            UpsertAchievement("Achievement_MasterChef", "master_chef", "Master Chef", "Complete Level 30!", AchievementMetricType.HighestLevelCompleted, 30, 100, star);
        }

        private static void UpgradeMainMenuScene()
        {
            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            // Persistent SaveManager + AppLifecycleHandler
            if (Object.FindAnyObjectByType<SaveManager>() == null)
            {
                GameObject smGo = new GameObject("SaveManager");
                smGo.AddComponent<SaveManager>();
                smGo.AddComponent<AppLifecycleHandler>();
            }

            MainMenuUI menuUI = Object.FindAnyObjectByType<MainMenuUI>();
            Transform safeRoot = GameObject.Find("SafeAreaRoot")?.transform;
            if (menuUI != null && safeRoot != null)
            {
                // Add Continue button if missing
                Transform existingCont = safeRoot.Find("ContinueButton");
                Button contBtn;
                Text contTxt;
                if (existingCont == null)
                {
                    contBtn = CreateButton("ContinueButton", safeRoot, uiFont, rounded, "CONTINUE (Lv 1)", SoftBlue, Color.white, 38, new Vector2(0.5f, 0.31f), new Vector2(540f, 104f));
                    contTxt = contBtn.GetComponentInChildren<Text>();
                }
                else
                {
                    contBtn = existingCont.GetComponent<Button>();
                    contTxt = existingCont.GetComponentInChildren<Text>();
                }

                Transform existingCoins = safeRoot.Find("SavedCoinsText");
                Text savedCoinsTxt;
                if (existingCoins == null)
                {
                    savedCoinsTxt = CreateText("SavedCoinsText", safeRoot, uiFont, "Saved Gold Coins: 0", 28, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
                    Place(savedCoinsTxt.rectTransform, new Vector2(0.5f, 0.135f), new Vector2(680f, 52f));
                }
                else
                {
                    savedCoinsTxt = existingCoins.GetComponent<Text>();
                }

                SerializedObject so = new SerializedObject(menuUI);
                so.FindProperty("continueButton").objectReferenceValue = contBtn;
                so.FindProperty("continueButtonText").objectReferenceValue = contTxt;
                so.FindProperty("savedCoinsText").objectReferenceValue = savedCoinsTxt;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(menuUI);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void UpgradeRestaurantScene()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");
            Sprite starFilled = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_star_filled.png");
            Sprite starEmpty = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_star_empty.png");

            // Load ALL LevelData & AchievementData strictly AFTER OpenScene()!
            var levels = new List<LevelData>();
            for (int i = 1; i <= 5; i++)
            {
                LevelData lv = AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/ScriptableObjects/Levels/Level_{i:00}.asset");
                if (lv != null) levels.Add(lv);
            }

            var achievements = new List<AchievementData>
            {
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_FirstBurger.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Happy10.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Meals100.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Decorator.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_MasterChef.asset")
            };

            GameObject mgrRoot = GameObject.Find("Managers");
            if (mgrRoot == null) mgrRoot = new GameObject("Managers");

            if (mgrRoot.GetComponent<AppLifecycleHandler>() == null) mgrRoot.AddComponent<AppLifecycleHandler>();

            EconomyManager economyMgr = mgrRoot.GetComponent<EconomyManager>();
            OrderManager orderMgr = mgrRoot.GetComponent<OrderManager>();
            CustomerManager customerMgr = mgrRoot.GetComponent<CustomerManager>();
            GameManager gameMgr = mgrRoot.GetComponent<GameManager>();
            AchievementManager achMgr = mgrRoot.GetComponent<AchievementManager>() ?? mgrRoot.AddComponent<AchievementManager>();
            LevelManager levelMgr = mgrRoot.GetComponent<LevelManager>() ?? mgrRoot.AddComponent<LevelManager>();

            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            if (canvasTr == null || safeRoot == null)
            {
                Debug.LogError("RestaurantCanvas/SafeAreaRoot not found. Run Phase 3 builder first.");
                return;
            }

            // 1. Level progress pill right below top bar
            Transform oldPill = safeRoot.Find("LevelProgressBadge");
            if (oldPill != null) Object.DestroyImmediate(oldPill.gameObject);
            GameObject lvPill = CreateCard("LevelProgressBadge", safeRoot, rounded, new Color(0.99f, 0.94f, 0.80f, 1f), new Vector2(0.50f, 0.892f), new Vector2(360f, 52f));
            Text lvText = CreateText("LevelProgressText", lvPill.transform, uiFont, "Lv 1  •  0/2", 26, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(lvText.rectTransform, 8, 2, 8, 2);

            // 2. Non-blocking Tutorial Overlay pill (Level 1 only)
            Transform oldTut = safeRoot.Find("TutorialBanner");
            if (oldTut != null) Object.DestroyImmediate(oldTut.gameObject);
            GameObject tutRoot = CreateCard("TutorialBanner", safeRoot, rounded, new Color(0.22f, 0.62f, 0.86f, 0.96f), new Vector2(0.50f, 0.662f), new Vector2(960f, 68f));
            Text tutTxt = CreateText("TutorialText", tutRoot.transform, uiFont, "Tutorial 1/6: Tap Bottom Bun!", 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(tutTxt.rectTransform, 14, 4, 14, 4);
            TutorialOverlayUI tutUI = tutRoot.AddComponent<TutorialOverlayUI>();
            SerializedObject tutSO = new SerializedObject(tutUI);
            tutSO.FindProperty("bannerRoot").objectReferenceValue = tutRoot;
            tutSO.FindProperty("tutorialText").objectReferenceValue = tutTxt;
            tutSO.ApplyModifiedPropertiesWithoutUndo();
            tutRoot.SetActive(false);

            // 3. Full-bleed Level Result Screen
            Transform oldRes = canvasTr.Find("LevelResultPanel");
            if (oldRes != null) Object.DestroyImmediate(oldRes.gameObject);
            GameObject resPanel = new GameObject("LevelResultPanel", typeof(RectTransform), typeof(Image));
            resPanel.transform.SetParent(canvasTr, false);
            Stretch(resPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            resPanel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.68f);

            GameObject resCard = CreateCard("ResultCard", resPanel.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(880f, 820f));
            Text resTitle = CreateText("TitleText", resCard.transform, uiFont, "Level 1: First Burger\nComplete!", 42, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(resTitle.rectTransform, new Vector2(0.5f, 0.86f), new Vector2(800f, 140f));

            // 3 Star slots
            var stars = new List<Image>();
            float[] starXs = { 0.30f, 0.50f, 0.70f };
            for (int i = 0; i < 3; i++)
            {
                GameObject sObj = new GameObject($"Star_{i}", typeof(RectTransform), typeof(Image));
                sObj.transform.SetParent(resCard.transform, false);
                Place(sObj.GetComponent<RectTransform>(), new Vector2(starXs[i], 0.66f), new Vector2(148f, 148f));
                Image sImg = sObj.GetComponent<Image>();
                sImg.sprite = starEmpty;
                sImg.preserveAspect = true;
                stars.Add(sImg);
            }

            Text summaryTxt = CreateText("SummaryText", resCard.transform, uiFont, "Customers Served: 2\nTotal Coins Earned: +80", 30, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(summaryTxt.rectTransform, new Vector2(0.5f, 0.47f), new Vector2(780f, 160f));

            Text unlockTxt = CreateText("UnlockText", resCard.transform, uiFont, "", 24, FontStyle.Bold, FreshGreen, TextAnchor.MiddleCenter);
            Place(unlockTxt.rectTransform, new Vector2(0.5f, 0.32f), new Vector2(780f, 96f));

            Button nextBtn = CreateButton("NextLevelButton", resCard.transform, uiFont, rounded, "Next Level", FreshGreen, Color.white, 36, new Vector2(0.50f, 0.19f), new Vector2(540f, 102f));
            Button replayBtn = CreateButton("ReplayButton", resCard.transform, uiFont, rounded, "Replay", SunnyOrange, Color.white, 30, new Vector2(0.28f, 0.08f), new Vector2(280f, 82f));
            Button menuBtn = CreateButton("MenuButton", resCard.transform, uiFont, rounded, "Main Menu", SoftBlue, Color.white, 30, new Vector2(0.72f, 0.08f), new Vector2(280f, 82f));

            LevelResultUI resUI = resPanel.AddComponent<LevelResultUI>();
            SerializedObject resSO = new SerializedObject(resUI);
            resSO.FindProperty("levelManager").objectReferenceValue = levelMgr;
            resSO.FindProperty("panelRoot").objectReferenceValue = resPanel;
            resSO.FindProperty("titleText").objectReferenceValue = resTitle;
            resSO.FindProperty("summaryText").objectReferenceValue = summaryTxt;
            resSO.FindProperty("unlockText").objectReferenceValue = unlockTxt;
            SetObjectList(resSO.FindProperty("starImages"), stars);
            resSO.FindProperty("filledStarSprite").objectReferenceValue = starFilled;
            resSO.FindProperty("emptyStarSprite").objectReferenceValue = starEmpty;
            resSO.FindProperty("nextLevelButton").objectReferenceValue = nextBtn;
            resSO.FindProperty("nextLevelButtonText").objectReferenceValue = nextBtn.GetComponentInChildren<Text>();
            resSO.FindProperty("replayButton").objectReferenceValue = replayBtn;
            resSO.FindProperty("menuButton").objectReferenceValue = menuBtn;
            resSO.ApplyModifiedPropertiesWithoutUndo();
            resPanel.SetActive(false);

            // Wire AchievementManager
            SerializedObject achSO = new SerializedObject(achMgr);
            achSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            SetObjectList(achSO.FindProperty("achievements"), achievements);
            achSO.ApplyModifiedPropertiesWithoutUndo();

            // Wire LevelManager
            SerializedObject lvSO = new SerializedObject(levelMgr);
            lvSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            lvSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            lvSO.FindProperty("customerManager").objectReferenceValue = customerMgr;
            lvSO.FindProperty("achievementManager").objectReferenceValue = achMgr;
            lvSO.FindProperty("levelResultUI").objectReferenceValue = resUI;
            lvSO.FindProperty("tutorialOverlayUI").objectReferenceValue = tutUI;
            SetObjectList(lvSO.FindProperty("levels"), levels);
            lvSO.ApplyModifiedPropertiesWithoutUndo();

            // Wire GameManager & GameplayHUD
            if (gameMgr != null)
            {
                SerializedObject gmSO = new SerializedObject(gameMgr);
                gmSO.FindProperty("levelManager").objectReferenceValue = levelMgr;
                gmSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gameMgr);
            }

            GameplayHUD hud = canvasTr.GetComponent<GameplayHUD>();
            if (hud != null)
            {
                SerializedObject hSO = new SerializedObject(hud);
                hSO.FindProperty("levelProgressText").objectReferenceValue = lvText;
                hSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static void UpsertLevel(int num, string title, int target, int bonus, int maxSim, bool tutorial, List<RecipeData> recipes, List<CustomerData> customers, RecipeData unlock)
        {
            string p = $"Assets/ScriptableObjects/Levels/Level_{num:00}.asset";
            LevelData a = AssetDatabase.LoadAssetAtPath<LevelData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<LevelData>(); AssetDatabase.CreateAsset(a, p); }
            a.levelNumber = num;
            a.worldId = "world_1_starter";
            a.levelTitle = title;
            a.targetCustomersToServe = target;
            a.completionCoinReward = bonus;
            a.maxSimultaneousCustomers = maxSim;
            a.hasVisualTutorial = tutorial;
            a.allowedRecipes = recipes;
            a.allowedCustomers = customers;
            a.unlocksRecipeOnComplete = unlock;
            a.twoStarHappyRatio = 0.70f;
            a.threeStarHappyRatio = 0.90f;
            EditorUtility.SetDirty(a);
        }

        private static void UpsertAchievement(string file, string id, string title, string desc, AchievementMetricType metric, int target, int reward, Sprite icon)
        {
            string p = $"Assets/ScriptableObjects/Achievements/{file}.asset";
            AchievementData a = AssetDatabase.LoadAssetAtPath<AchievementData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<AchievementData>(); AssetDatabase.CreateAsset(a, p); }
            a.achievementId = id;
            a.title = title;
            a.description = desc;
            a.metricType = metric;
            a.targetValue = target;
            a.coinReward = reward;
            a.badgeIcon = icon;
            EditorUtility.SetDirty(a);
        }

        private static RecipeData LoadRec(string file) => AssetDatabase.LoadAssetAtPath<RecipeData>($"Assets/ScriptableObjects/Recipes/{file}.asset");
        private static CustomerData LoadCust(string file) => AssetDatabase.LoadAssetAtPath<CustomerData>($"Assets/ScriptableObjects/Customers/{file}.asset");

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
            Stretch(t.rectTransform, 8, 4, 8, 4);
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
