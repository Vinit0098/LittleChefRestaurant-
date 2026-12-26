using System.Collections.Generic;
using System.IO;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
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
    /// One-click Phase 3 builder: creates all 6 animal customers, all 6 World 1 starter foods
    /// + 2 combos, 4 interactive kitchen stations, FIFO order queue strip, forgiving patience,
    /// and preserves Phase 2 SafeArea & Android Portrait setup.
    /// </summary>
    public static class LittleChefPhase3Builder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);
        private static readonly Color GoldHighlight = new Color(1f, 0.84f, 0.22f, 1f);

        [MenuItem("Little Chef/Phase 3: Build All 6 Customers & 6 Foods", false, 30)]
        public static void BuildPhase3Restaurant()
        {
            LittleChefPhase3ArtGenerator.GenerateAllPhase3Sprites();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);

            // --- Ingredients ---
            var bunBottom = UpsertIngredient("Ingredient_BottomBun", "bun_bottom", "Bottom Bun", IngredientCategory.Bread, StationType.None, false, "Assets/Art/Ingredients/bun_bottom.png", 24f);
            var lettuce = UpsertIngredient("Ingredient_Lettuce", "lettuce", "Lettuce", IngredientCategory.Topping, StationType.None, false, "Assets/Art/Ingredients/lettuce.png", 20f);
            var tomato = UpsertIngredient("Ingredient_Tomato", "tomato", "Tomato", IngredientCategory.Topping, StationType.None, false, "Assets/Art/Ingredients/tomato.png", 20f);
            var cheese = UpsertIngredient("Ingredient_Cheese", "cheese", "Cheese", IngredientCategory.Cheese, StationType.None, false, "Assets/Art/Ingredients/cheese.png", 16f);
            var pattyCooked = UpsertIngredient("Ingredient_CookedPatty", "patty_cooked", "Cooked Patty", IngredientCategory.Protein, StationType.Stove, true, "Assets/Art/Ingredients/patty_cooked.png", 28f);
            var bunTop = UpsertIngredient("Ingredient_TopBun", "bun_top", "Top Bun", IngredientCategory.Bread, StationType.None, false, "Assets/Art/Ingredients/bun_top.png", 32f);

            var potatoRaw = UpsertIngredient("Ingredient_PotatoRaw", "potato_raw", "Raw Potatoes", IngredientCategory.Potato, StationType.None, false, "Assets/Art/Ingredients/potato_raw.png", 24f);
            var friesGolden = UpsertIngredient("Ingredient_FriesGolden", "fries_golden", "Golden Fries", IngredientCategory.Potato, StationType.Fryer, true, "Assets/Art/Ingredients/fries_golden.png", 28f);
            var fryBox = UpsertIngredient("Ingredient_FryBox", "fry_box", "Fry Box", IngredientCategory.Cup, StationType.None, false, "Assets/Art/Ingredients/fry_box.png", 16f);

            var breadBottom = UpsertIngredient("Ingredient_BreadBottom", "bread_bottom", "Bottom Bread", IngredientCategory.Bread, StationType.None, false, "Assets/Art/Ingredients/bread_bottom.png", 22f);
            var breadTop = UpsertIngredient("Ingredient_BreadTop", "bread_top", "Top Bread", IngredientCategory.Bread, StationType.None, false, "Assets/Art/Ingredients/bread_top.png", 28f);

            var hotdogBun = UpsertIngredient("Ingredient_HotDogBun", "hotdog_bun", "Hot Dog Bun", IngredientCategory.Bread, StationType.None, false, "Assets/Art/Ingredients/hotdog_bun.png", 14f);
            var sausageCooked = UpsertIngredient("Ingredient_SausageCooked", "sausage_cooked", "Cooked Sausage", IngredientCategory.Protein, StationType.Stove, true, "Assets/Art/Ingredients/sausage_cooked.png", 16f);
            var mustardSauce = UpsertIngredient("Ingredient_MustardSauce", "mustard_sauce", "Mustard Sauce", IngredientCategory.Sauce, StationType.None, false, "Assets/Art/Ingredients/mustard_sauce.png", 14f);

            var cupEmpty = UpsertIngredient("Ingredient_CupEmpty", "cup_empty", "Cup", IngredientCategory.Cup, StationType.None, false, "Assets/Art/Ingredients/cup_empty.png", 0f);
            var lemonIce = UpsertIngredient("Ingredient_LemonIce", "lemon_ice", "Lemon & Ice", IngredientCategory.DrinkAddon, StationType.None, false, "Assets/Art/Ingredients/lemon_ice.png", 0f);
            var lemonadePoured = UpsertIngredient("Ingredient_LemonadePoured", "lemonade_poured", "Pour Lemonade", IngredientCategory.Liquid, StationType.DrinkStation, true, "Assets/Art/Ingredients/lemonade_poured.png", 0f);

            // Configure smooth in-place glass upgrades for Lemonade (zero overlapping double cups!).
            Sprite cupLemonIceSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/cup_lemon_ice.png");
            cupEmpty.replacesPreviousLayers = true;
            cupEmpty.customLayerSize = new Vector2(190f, 200f);
            cupEmpty.customYOffset = 68f;
            EditorUtility.SetDirty(cupEmpty);

            lemonIce.assemblySprite = cupLemonIceSpr;
            lemonIce.replacesPreviousLayers = true;
            lemonIce.customLayerSize = new Vector2(190f, 200f);
            lemonIce.customYOffset = 68f;
            EditorUtility.SetDirty(lemonIce);

            lemonadePoured.replacesPreviousLayers = true;
            lemonadePoured.customLayerSize = new Vector2(190f, 200f);
            lemonadePoured.customYOffset = 68f;
            EditorUtility.SetDirty(lemonadePoured);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Reload flushed ingredients
            bunBottom = LoadIng("Ingredient_BottomBun"); lettuce = LoadIng("Ingredient_Lettuce"); tomato = LoadIng("Ingredient_Tomato");
            cheese = LoadIng("Ingredient_Cheese"); pattyCooked = LoadIng("Ingredient_CookedPatty"); bunTop = LoadIng("Ingredient_TopBun");
            potatoRaw = LoadIng("Ingredient_PotatoRaw"); friesGolden = LoadIng("Ingredient_FriesGolden"); fryBox = LoadIng("Ingredient_FryBox");
            breadBottom = LoadIng("Ingredient_BreadBottom"); breadTop = LoadIng("Ingredient_BreadTop");
            hotdogBun = LoadIng("Ingredient_HotDogBun"); sausageCooked = LoadIng("Ingredient_SausageCooked"); mustardSauce = LoadIng("Ingredient_MustardSauce");
            cupEmpty = LoadIng("Ingredient_CupEmpty"); lemonIce = LoadIng("Ingredient_LemonIce"); lemonadePoured = LoadIng("Ingredient_LemonadePoured");

            // --- All 6 Starter Foods (OVERRIDE 1 strictly enforced!) ---
            var rBurger = UpsertRecipe("Recipe_Burger", "burger", "Burger", 15, false,
                new List<IngredientData> { bunBottom, lettuce, tomato, pattyCooked, bunTop },
                null,
                new List<StationType> { StationType.Counter, StationType.Stove },
                "Assets/Art/Food/food_burger.png", 1,
                "Bottom Bun -> Lettuce -> Tomato -> Cooked Patty -> Top Bun (NO cheese!)");

            var rCheeseburger = UpsertRecipe("Recipe_Cheeseburger", "cheeseburger", "Cheeseburger", 20, false,
                new List<IngredientData> { bunBottom, lettuce, tomato, cheese, pattyCooked, bunTop },
                null,
                new List<StationType> { StationType.Counter, StationType.Stove },
                "Assets/Art/Food/food_cheeseburger.png", 16,
                "Bottom Bun -> Lettuce -> Tomato -> Cheese -> Cooked Patty -> Top Bun.");

            var rFries = UpsertRecipe("Recipe_Fries", "fries", "French Fries", 12, false,
                new List<IngredientData> { potatoRaw, friesGolden, fryBox },
                null,
                new List<StationType> { StationType.Fryer, StationType.Counter },
                "Assets/Art/Food/food_fries.png", 6,
                "Raw Potatoes -> Fry until golden -> Serve in Fry Box.");

            var rSandwich = UpsertRecipe("Recipe_Sandwich", "sandwich", "Sandwich", 14, false,
                new List<IngredientData> { breadBottom, lettuce, tomato, cheese, breadTop },
                null,
                new List<StationType> { StationType.Counter },
                "Assets/Art/Food/food_sandwich.png", 16,
                "Bottom Bread -> Lettuce -> Tomato -> Cheese -> Top Bread.");

            var rHotDog = UpsertRecipe("Recipe_HotDog", "hotdog", "Hot Dog", 13, false,
                new List<IngredientData> { hotdogBun, sausageCooked, mustardSauce },
                null,
                new List<StationType> { StationType.Stove, StationType.Counter },
                "Assets/Art/Food/food_hotdog.png", 16,
                "Hot Dog Bun -> Cooked Sausage -> Mustard Sauce.");

            var rLemonade = UpsertRecipe("Recipe_Lemonade", "lemonade", "Lemonade", 10, false,
                new List<IngredientData> { cupEmpty, lemonIce, lemonadePoured },
                null,
                new List<StationType> { StationType.DrinkStation },
                "Assets/Art/Food/food_lemonade.png", 6,
                "Cup -> Lemon & Ice -> Pour Lemonade to the green fill line.");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            rBurger = LoadRec("Recipe_Burger"); rCheeseburger = LoadRec("Recipe_Cheeseburger"); rFries = LoadRec("Recipe_Fries");
            rSandwich = LoadRec("Recipe_Sandwich"); rHotDog = LoadRec("Recipe_HotDog"); rLemonade = LoadRec("Recipe_Lemonade");

            var rComboClassic = UpsertRecipe("Recipe_ComboClassic", "combo_classic", "Classic Combo", 35, true,
                new List<IngredientData>(),
                new List<RecipeData> { rBurger, rFries, rLemonade },
                new List<StationType> { StationType.Counter, StationType.Stove, StationType.Fryer, StationType.DrinkStation },
                "Assets/Art/Food/food_combo_classic.png", 8,
                "Burger + French Fries + Lemonade!");

            var rComboCheese = UpsertRecipe("Recipe_ComboCheese", "combo_cheese", "Cheese Combo", 35, true,
                new List<IngredientData>(),
                new List<RecipeData> { rCheeseburger, rFries, rLemonade },
                new List<StationType> { StationType.Counter, StationType.Stove, StationType.Fryer, StationType.DrinkStation },
                "Assets/Art/Food/food_combo_classic.png", 18,
                "Cheeseburger + French Fries + Lemonade!");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            rComboClassic = LoadRec("Recipe_ComboClassic"); rComboCheese = LoadRec("Recipe_ComboCheese");

            // --- All 6 Animal Customers (OVERRIDE 4: World 1 foods & combos ONLY) ---
            var cBenny = UpsertCustomer("Customer_BennyBear", "benny_bear", "Benny Bear", "customer_benny_bear", new List<RecipeData> { rBurger, rComboClassic });
            var cCoco = UpsertCustomer("Customer_CocoBunny", "coco_bunny", "Coco Bunny", "customer_coco_bunny", new List<RecipeData> { rSandwich, rLemonade });
            var cMax = UpsertCustomer("Customer_MaxFox", "max_fox", "Max Fox", "customer_max_fox", new List<RecipeData> { rHotDog, rFries });
            var cMimi = UpsertCustomer("Customer_MimiCat", "mimi_cat", "Mimi Cat", "customer_mimi_cat", new List<RecipeData> { rLemonade, rSandwich });
            var cOliver = UpsertCustomer("Customer_OliverPanda", "oliver_panda", "Oliver Panda", "customer_oliver_panda", new List<RecipeData> { rBurger, rCheeseburger });
            var cLeo = UpsertCustomer("Customer_LeoLion", "leo_lion", "Leo Lion", "customer_leo_lion", new List<RecipeData> { rCheeseburger, rComboCheese });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Pass asset file names only; load AFTER NewScene() so Unity 6.7 never unloads them!
            BuildRestaurantScene(uiFont);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(RestaurantScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Debug.Log("Little Chef Restaurant — Phase 3 built! All 6 customers, 6 foods, 2 combos, and 4 stations are ready.");
        }

        private static void BuildRestaurantScene(Font uiFont)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Load ALL ScriptableObjects strictly AFTER NewScene() so Unity 6.7 keeps valid fileIDs!
            var allCustomers = new List<CustomerData>
            {
                LoadCust("Customer_BennyBear"), LoadCust("Customer_CocoBunny"), LoadCust("Customer_MaxFox"),
                LoadCust("Customer_MimiCat"), LoadCust("Customer_OliverPanda"), LoadCust("Customer_LeoLion")
            };
            var allRecipes = new List<RecipeData>
            {
                LoadRec("Recipe_Burger"), LoadRec("Recipe_Cheeseburger"), LoadRec("Recipe_Fries"),
                LoadRec("Recipe_Sandwich"), LoadRec("Recipe_HotDog"), LoadRec("Recipe_Lemonade"),
                LoadRec("Recipe_ComboClassic"), LoadRec("Recipe_ComboCheese")
            };
            var allIngredients = new List<IngredientData>
            {
                LoadIng("Ingredient_BottomBun"), LoadIng("Ingredient_Lettuce"), LoadIng("Ingredient_Tomato"),
                LoadIng("Ingredient_Cheese"), LoadIng("Ingredient_CookedPatty"), LoadIng("Ingredient_TopBun"),
                LoadIng("Ingredient_PotatoRaw"), LoadIng("Ingredient_FriesGolden"), LoadIng("Ingredient_FryBox"),
                LoadIng("Ingredient_BreadBottom"), LoadIng("Ingredient_BreadTop"),
                LoadIng("Ingredient_HotDogBun"), LoadIng("Ingredient_SausageCooked"), LoadIng("Ingredient_MustardSauce"),
                LoadIng("Ingredient_CupEmpty"), LoadIng("Ingredient_LemonIce"), LoadIng("Ingredient_LemonadePoured")
            };

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.98f, 0.92f, 0.80f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            camObj.AddComponent<AudioListener>();

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            InputSystemUIInputModule uiModule = esObj.AddComponent<InputSystemUIInputModule>();
            uiModule.AssignDefaultActions();

            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");
            Sprite bubble = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_speech_bubble.png");
            Sprite barFill = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_bar_fill.png");
            Sprite wall = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Backgrounds/bg_wall_default.png");
            Sprite counterSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Kitchen/station_counter.png");
            Sprite plateSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Kitchen/plate_assembly.png");
            Sprite coinSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_coin.png");
            GameObject layerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Food/AssemblyLayer.prefab");
            GameObject ingBtnPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/IngredientButton.prefab");

            // Managers
            GameObject mgrRoot = new GameObject("Managers");
            EconomyManager economyMgr = mgrRoot.AddComponent<EconomyManager>();
            OrderManager orderMgr = mgrRoot.AddComponent<OrderManager>();
            CustomerManager customerMgr = mgrRoot.AddComponent<CustomerManager>();
            KitchenController kitchenCtrl = mgrRoot.AddComponent<KitchenController>();
            CookingManager cookingMgr = mgrRoot.AddComponent<CookingManager>();
            UIManager uiMgr = mgrRoot.AddComponent<UIManager>();
            GameManager gameMgr = mgrRoot.AddComponent<GameManager>();

            // Portrait Responsive Canvas + SafeAreaRoot
            GameObject canvasObj = new GameObject("RestaurantCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(ResponsiveCanvasScaler));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            // Full-bleed background wall outside SafeArea
            GameObject bgObj = UI("BackgroundWall", canvasObj.transform);
            Stretch(bgObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.sprite = wall;

            GameObject safeRoot = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaFitter));
            safeRoot.transform.SetParent(canvasObj.transform, false);
            Stretch(safeRoot.GetComponent<RectTransform>(), 0, 0, 0, 0);

            // --- TOP BAR (Coins + 3 Queue Cards + Menu) ---
            GameObject coinBadge = Card("CoinBadge", safeRoot.transform, rounded, CreamCard, new Vector2(0.16f, 0.945f), new Vector2(260f, 84f));
            Img("CoinIcon", coinBadge.transform, coinSpr, new Vector2(0.20f, 0.5f), new Vector2(56f, 56f));
            Text coinsText = Txt("CoinsText", coinBadge.transform, uiFont, "Coins: 0", 30, FontStyle.Bold, WarmBrown, TextAnchor.MiddleLeft);
            coinsText.rectTransform.anchorMin = new Vector2(0.36f, 0f);
            coinsText.rectTransform.anchorMax = new Vector2(0.96f, 1f);
            coinsText.rectTransform.offsetMin = Vector2.zero;
            coinsText.rectTransform.offsetMax = Vector2.zero;

            var queueCardList = new List<OrderBubbleUI>();
            float[] qXs = { 0.41f, 0.56f, 0.71f };
            for (int i = 0; i < 3; i++)
            {
                OrderBubbleUI qCard = BuildQueueCard($"QueueCard_{i}", safeRoot.transform, uiFont, rounded, barFill, new Vector2(qXs[i], 0.945f));
                queueCardList.Add(qCard);
            }

            Button menuBtn = Btn("MenuButton", safeRoot.transform, uiFont, rounded, "Menu", SoftBlue, Color.white, 28, new Vector2(0.89f, 0.945f), new Vector2(150f, 80f));

            // --- DINING AREA (3 Seats) ---
            GameObject diningArea = UI("DiningArea", safeRoot.transform);
            RectTransform dRt = diningArea.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0f, 0.645f);
            dRt.anchorMax = new Vector2(1f, 0.895f);
            dRt.offsetMin = Vector2.zero;
            dRt.offsetMax = Vector2.zero;

            var seatCtrls = new List<SeatController>();
            float[] seatXs = { 0.18f, 0.50f, 0.82f };
            for (int i = 0; i < 3; i++)
            {
                SeatController seat = BuildCustomerSeat($"Seat_{i}", diningArea.transform, i, uiFont, rounded, bubble, barFill, new Vector2(seatXs[i], 0.46f));
                seatCtrls.Add(seat);
            }

            // Wooden counter edge-to-edge
            GameObject counterObj = UI("KitchenCounter", safeRoot.transform);
            RectTransform cRt = counterObj.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 0.630f);
            cRt.anchorMax = new Vector2(1f, 0.630f);
            cRt.sizeDelta = new Vector2(0f, 78f);
            Image cImg = counterObj.AddComponent<Image>();
            cImg.sprite = counterSpr;

            // --- ORDER CHECKLIST & HINT ---
            GameObject stepsCard = Card("OrderStepsCard", safeRoot.transform, rounded, CreamCard, new Vector2(0.5f, 0.575f), new Vector2(1010f, 108f));
            Text orderStepsText = Txt("OrderStepsText", stepsCard.transform, uiFont, "Loading orders...", 22, FontStyle.Normal, WarmBrown, TextAnchor.MiddleCenter);
            orderStepsText.supportRichText = true;
            Stretch(orderStepsText.rectTransform, 14, 6, 14, 6);

            GameObject hintCard = Card("HintBanner", safeRoot.transform, rounded, new Color(1f, 0.96f, 0.82f, 1f), new Vector2(0.5f, 0.512f), new Vector2(1010f, 72f));
            Image hintBg = hintCard.GetComponent<Image>();
            Text hintText = Txt("HintText", hintCard.transform, uiFont, "Tap an ingredient or a glowing station!", 26, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(hintText.rectTransform, 16, 4, 16, 4);

            // --- STATION SWITCHER TABS ---
            GameObject tabBar = UI("StationTabBar", safeRoot.transform);
            Place(tabBar.GetComponent<RectTransform>(), new Vector2(0.5f, 0.452f), new Vector2(1010f, 82f));
            HorizontalLayoutGroup hlg = tabBar.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            BuildTab("Tab_Counter", tabBar.transform, uiFont, rounded, "Counter", out Button counterTab, out Image counterBg, out GameObject counterDot);
            BuildTab("Tab_Stove", tabBar.transform, uiFont, rounded, "Stove", out Button stoveTab, out Image stoveBg, out GameObject stoveDot);
            BuildTab("Tab_Fryer", tabBar.transform, uiFont, rounded, "Fryer", out Button fryerTab, out Image fryerBg, out GameObject fryerDot);
            BuildTab("Tab_Drinks", tabBar.transform, uiFont, rounded, "Drinks", out Button drinkTab, out Image drinkBg, out GameObject drinkDot);

            // --- STATION WORKSPACE (y = 0.11..0.42) ---
            GameObject workspace = UI("StationWorkspace", safeRoot.transform);
            RectTransform wRt = workspace.GetComponent<RectTransform>();
            wRt.anchorMin = new Vector2(0f, 0.105f);
            wRt.anchorMax = new Vector2(1f, 0.420f);
            wRt.offsetMin = Vector2.zero;
            wRt.offsetMax = Vector2.zero;

            // 1. COUNTER PANEL
            GameObject counterPanel = UI("CounterPanel", workspace.transform);
            Stretch(counterPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);

            GameObject plateObj = Img("AssemblyPlate", counterPanel.transform, plateSpr, new Vector2(0.5f, 0.78f), new Vector2(440f, 175f));
            GameObject layerContainer = UI("LayerContainer", plateObj.transform);
            Stretch(layerContainer.GetComponent<RectTransform>(), 0, 0, 0, 0);
            AssemblyPlate plate = plateObj.AddComponent<AssemblyPlate>();
            SerializedObject plateSO = new SerializedObject(plate);
            plateSO.FindProperty("layerContainer").objectReferenceValue = layerContainer.GetComponent<RectTransform>();
            plateSO.FindProperty("layerPrefab").objectReferenceValue = layerPrefab;
            plateSO.FindProperty("baseStartY").floatValue = 16f;
            plateSO.FindProperty("layerSize").vector2Value = new Vector2(265f, 132f);
            plateSO.ApplyModifiedPropertiesWithoutUndo();

            GameObject trayCard = Card("IngredientTray", counterPanel.transform, rounded, new Color(0.95f, 0.87f, 0.72f, 1f), new Vector2(0.5f, 0.30f), new Vector2(1010f, 340f));
            GridLayoutGroup grid = trayCard.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(300f, 146f);
            grid.spacing = new Vector2(18f, 14f);
            grid.padding = new RectOffset(28, 28, 16, 16);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;

            var trayCtrls = new List<IngredientController>();
            for (int i = 0; i < 6; i++)
            {
                GameObject btnObj = PrefabUtility.InstantiatePrefab(ingBtnPrefab, trayCard.transform) as GameObject;
                btnObj.name = $"TraySlot_{i}";
                IngredientController ic = btnObj.GetComponent<IngredientController>();
                SerializedObject iso = new SerializedObject(ic);
                iso.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
                iso.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(ic);
                trayCtrls.Add(ic);
            }

            // 2. STOVE PANEL (Patty + Sausage with Flip Cue!)
            GameObject stovePanel = UI("StovePanel", workspace.transform);
            Stretch(stovePanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            StationController pattyStation = BuildStationCard("Stove_Patty", stovePanel.transform, uiFont, rounded, barFill,
                StationType.Stove, StationController.StationMode.GrillFlip, "patty_cooked", "Patty", 2.4f,
                "Assets/Art/Ingredients/patty_raw.png", "Assets/Art/Ingredients/patty_cooked.png", new Vector2(0.27f, 0.50f), new Vector2(450f, 470f));
            StationController sausageStation = BuildStationCard("Stove_Sausage", stovePanel.transform, uiFont, rounded, barFill,
                StationType.Stove, StationController.StationMode.GrillFlip, "sausage_cooked", "Sausage", 2.2f,
                "Assets/Art/Ingredients/sausage_raw.png", "Assets/Art/Ingredients/sausage_cooked.png", new Vector2(0.73f, 0.50f), new Vector2(450f, 470f));
            stovePanel.SetActive(false);

            // 3. FRYER PANEL
            GameObject fryerPanel = UI("FryerPanel", workspace.transform);
            Stretch(fryerPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            StationController friesStation = BuildStationCard("Fryer_Potatoes", fryerPanel.transform, uiFont, rounded, barFill,
                StationType.Fryer, StationController.StationMode.FryerBubble, "fries_golden", "Golden Fries", 2.6f,
                "Assets/Art/Ingredients/potato_raw.png", "Assets/Art/Ingredients/fries_golden.png", new Vector2(0.50f, 0.50f), new Vector2(560f, 470f));
            fryerPanel.SetActive(false);

            // 4. DRINK STATION PANEL (Live golden pouring stream + rising liquid + visible green fill line!)
            GameObject drinkPanel = UI("DrinkPanel", workspace.transform);
            Stretch(drinkPanel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            StationController drinkStation = BuildStationCard("Drink_Lemonade", drinkPanel.transform, uiFont, rounded, barFill,
                StationType.DrinkStation, StationController.StationMode.DrinkFillLine, "lemonade_poured", "Lemonade", 2.2f,
                "Assets/Art/Ingredients/cup_lemon_ice.png", "Assets/Art/Ingredients/lemonade_poured.png", new Vector2(0.50f, 0.50f), new Vector2(560f, 470f));
            drinkPanel.SetActive(false);

            // --- BOTTOM ACTION BAR ---
            Button clearBtn = Btn("ClearPlateButton", safeRoot.transform, uiFont, rounded, "Clear Plate", SunnyOrange, Color.white, 32, new Vector2(0.24f, 0.052f), new Vector2(340f, 100f));
            Button serveBtn = Btn("ServeButton", safeRoot.transform, uiFont, rounded, "SERVE!", new Color(0.62f, 0.67f, 0.70f, 1f), Color.white, 42, new Vector2(0.68f, 0.052f), new Vector2(490f, 104f));
            Image serveImg = serveBtn.GetComponent<Image>();

            // --- WIRE ALL MANAGERS ---
            SerializedObject orderSO = new SerializedObject(orderMgr);
            orderSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            orderSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject custMgrSO = new SerializedObject(customerMgr);
            custMgrSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            SetObjectList(custMgrSO.FindProperty("seats"), seatCtrls);
            SetObjectList(custMgrSO.FindProperty("customerPool"), allCustomers);
            SetObjectList(custMgrSO.FindProperty("recipePool"), allRecipes);
            custMgrSO.FindProperty("maxSimultaneousCustomers").intValue = 3;
            custMgrSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject kitchenSO = new SerializedObject(kitchenCtrl);
            kitchenSO.FindProperty("counterPanel").objectReferenceValue = counterPanel;
            kitchenSO.FindProperty("stovePanel").objectReferenceValue = stovePanel;
            kitchenSO.FindProperty("fryerPanel").objectReferenceValue = fryerPanel;
            kitchenSO.FindProperty("drinkPanel").objectReferenceValue = drinkPanel;
            SetObjectList(kitchenSO.FindProperty("stations"), new List<StationController> { pattyStation, sausageStation, friesStation, drinkStation });
            kitchenSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject cookSO = new SerializedObject(cookingMgr);
            cookSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            cookSO.FindProperty("customerManager").objectReferenceValue = customerMgr;
            cookSO.FindProperty("kitchenController").objectReferenceValue = kitchenCtrl;
            cookSO.FindProperty("assemblyPlate").objectReferenceValue = plate;
            cookSO.ApplyModifiedPropertiesWithoutUndo();

            GameplayHUD hud = canvasObj.AddComponent<GameplayHUD>();
            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("gameManager").objectReferenceValue = gameMgr;
            hudSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            hudSO.FindProperty("kitchenController").objectReferenceValue = kitchenCtrl;
            hudSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
            hudSO.FindProperty("coinsText").objectReferenceValue = coinsText;
            hudSO.FindProperty("coinsBadgeRect").objectReferenceValue = coinBadge.GetComponent<RectTransform>();
            hudSO.FindProperty("menuButton").objectReferenceValue = menuBtn;
            SetObjectList(hudSO.FindProperty("queueCards"), queueCardList);
            hudSO.FindProperty("orderStepsText").objectReferenceValue = orderStepsText;
            hudSO.FindProperty("hintText").objectReferenceValue = hintText;
            hudSO.FindProperty("hintBackground").objectReferenceValue = hintBg;
            hudSO.FindProperty("counterTabButton").objectReferenceValue = counterTab;
            hudSO.FindProperty("stoveTabButton").objectReferenceValue = stoveTab;
            hudSO.FindProperty("fryerTabButton").objectReferenceValue = fryerTab;
            hudSO.FindProperty("drinkTabButton").objectReferenceValue = drinkTab;
            hudSO.FindProperty("counterTabBg").objectReferenceValue = counterBg;
            hudSO.FindProperty("stoveTabBg").objectReferenceValue = stoveBg;
            hudSO.FindProperty("fryerTabBg").objectReferenceValue = fryerBg;
            hudSO.FindProperty("drinkTabBg").objectReferenceValue = drinkBg;
            hudSO.FindProperty("counterCueDot").objectReferenceValue = counterDot;
            hudSO.FindProperty("stoveCueDot").objectReferenceValue = stoveDot;
            hudSO.FindProperty("fryerCueDot").objectReferenceValue = fryerDot;
            hudSO.FindProperty("drinkCueDot").objectReferenceValue = drinkDot;
            SetObjectList(hudSO.FindProperty("trayButtons"), trayCtrls);
            SetObjectList(hudSO.FindProperty("allWorld1Ingredients"), allIngredients);
            hudSO.FindProperty("serveButton").objectReferenceValue = serveBtn;
            hudSO.FindProperty("serveButtonImage").objectReferenceValue = serveImg;
            hudSO.FindProperty("clearPlateButton").objectReferenceValue = clearBtn;
            hudSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject uiSO = new SerializedObject(uiMgr);
            uiSO.FindProperty("gameplayHUD").objectReferenceValue = hud;
            uiSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject gameSO = new SerializedObject(gameMgr);
            gameSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            gameSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            gameSO.FindProperty("customerManager").objectReferenceValue = customerMgr;
            gameSO.FindProperty("kitchenController").objectReferenceValue = kitchenCtrl;
            gameSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
            gameSO.FindProperty("uiManager").objectReferenceValue = uiMgr;
            gameSO.ApplyModifiedPropertiesWithoutUndo();

            // Fail-loud sanity check so zero null asset references can ever sneak into a built scene.
            int nullCount = 0;
            foreach (var c in allCustomers) if (c == null) nullCount++;
            foreach (var r in allRecipes) if (r == null) nullCount++;
            foreach (var ing in allIngredients) if (ing == null) nullCount++;
            if (nullCount > 0)
            {
                Debug.LogError($"Phase 3 sanity check found {nullCount} null ScriptableObject references!");
            }

            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static OrderBubbleUI BuildQueueCard(string name, Transform parent, Font font, Sprite rounded, Sprite barFill, Vector2 anchor)
        {
            GameObject card = Card(name, parent, rounded, CreamCard, anchor, new Vector2(142f, 92f));
            Button btn = card.AddComponent<Button>();
            btn.targetGraphic = card.GetComponent<Image>();

            Image icon = Img("Icon", card.transform, null, new Vector2(0.32f, 0.56f), new Vector2(66f, 58f)).GetComponent<Image>();
            Text rew = Txt("Reward", card.transform, font, "+15", 22, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(rew.rectTransform, new Vector2(0.74f, 0.56f), new Vector2(64f, 48f));

            GameObject barBg = Img("PatienceBg", card.transform, barFill, new Vector2(0.5f, 0.14f), new Vector2(120f, 12f));
            barBg.GetComponent<Image>().color = new Color(0.84f, 0.80f, 0.72f, 1f);
            GameObject barObj = UI("PatienceFill", barBg.transform);
            Stretch(barObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            Image fill = barObj.AddComponent<Image>();
            fill.sprite = barFill;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 1f;
            fill.color = FreshGreen;

            OrderBubbleUI ui = card.AddComponent<OrderBubbleUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("cardButton").objectReferenceValue = btn;
            so.FindProperty("backgroundImage").objectReferenceValue = card.GetComponent<Image>();
            so.FindProperty("foodIconImage").objectReferenceValue = icon;
            so.FindProperty("patienceFillImage").objectReferenceValue = fill;
            so.FindProperty("rewardText").objectReferenceValue = rew;
            so.ApplyModifiedPropertiesWithoutUndo();
            return ui;
        }

        private static SeatController BuildCustomerSeat(string name, Transform parent, int idx, Font font, Sprite rounded, Sprite bubble, Sprite barFill, Vector2 anchor)
        {
            GameObject root = UI(name, parent);
            Place(root.GetComponent<RectTransform>(), anchor, new Vector2(300f, 430f));

            GameObject hlObj = Card("SelectedHighlight", root.transform, rounded, new Color(1f, 0.84f, 0.22f, 0.45f), new Vector2(0.5f, 0.45f), new Vector2(280f, 360f));
            Image hlImg = hlObj.GetComponent<Image>();
            hlImg.enabled = false;

            GameObject bubbleObj = Card("OrderBubble", root.transform, bubble, CreamCard, new Vector2(0.5f, 0.84f), new Vector2(236f, 138f));
            Image foodIcon = Img("OrderFoodIcon", bubbleObj.transform, null, new Vector2(0.32f, 0.56f), new Vector2(96f, 82f)).GetComponent<Image>();
            Text orderLabel = Txt("OrderLabel", bubbleObj.transform, font, "Burger\n+15", 22, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(orderLabel.rectTransform, new Vector2(0.73f, 0.56f), new Vector2(108f, 80f));

            GameObject pBg = Img("PatienceBg", bubbleObj.transform, barFill, new Vector2(0.5f, 0.12f), new Vector2(198f, 14f));
            pBg.GetComponent<Image>().color = new Color(0.84f, 0.80f, 0.72f, 1f);
            GameObject pFillObj = UI("PatienceFill", pBg.transform);
            Stretch(pFillObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            Image pFill = pFillObj.AddComponent<Image>();
            pFill.sprite = barFill;
            pFill.type = Image.Type.Filled;
            pFill.fillMethod = Image.FillMethod.Horizontal;
            pFill.fillAmount = 1f;
            pFill.color = FreshGreen;

            GameObject charObj = Img("CharacterImage", root.transform, null, new Vector2(0.5f, 0.40f), new Vector2(215f, 215f));
            Image charImg = charObj.GetComponent<Image>();
            Text nameTxt = Txt("CustomerName", root.transform, font, "Customer", 24, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(nameTxt.rectTransform, new Vector2(0.5f, 0.08f), new Vector2(250f, 40f));

            Button selBtn = root.AddComponent<Button>();
            Image hit = root.AddComponent<Image>();
            hit.color = new Color(0, 0, 0, 0);
            selBtn.targetGraphic = hit;

            CustomerController cc = root.AddComponent<CustomerController>();
            SerializedObject ccSO = new SerializedObject(cc);
            ccSO.FindProperty("characterImage").objectReferenceValue = charImg;
            ccSO.FindProperty("orderBubbleRoot").objectReferenceValue = bubbleObj;
            ccSO.FindProperty("orderFoodIcon").objectReferenceValue = foodIcon;
            ccSO.FindProperty("orderLabelText").objectReferenceValue = orderLabel;
            ccSO.FindProperty("customerNameText").objectReferenceValue = nameTxt;
            ccSO.FindProperty("patienceFillImage").objectReferenceValue = pFill;
            ccSO.FindProperty("selectedHighlight").objectReferenceValue = hlImg;
            ccSO.FindProperty("selectButton").objectReferenceValue = selBtn;
            ccSO.ApplyModifiedPropertiesWithoutUndo();

            SeatController seat = root.AddComponent<SeatController>();
            SerializedObject seatSO = new SerializedObject(seat);
            seatSO.FindProperty("seatIndex").intValue = idx;
            seatSO.FindProperty("isUnlocked").boolValue = true;
            seatSO.FindProperty("customerSlot").objectReferenceValue = cc;
            seatSO.ApplyModifiedPropertiesWithoutUndo();
            return seat;
        }

        private static void BuildTab(string name, Transform parent, Font font, Sprite rounded, string label, out Button btn, out Image bg, out GameObject dot)
        {
            GameObject obj = UI(name, parent);
            bg = obj.AddComponent<Image>();
            bg.sprite = rounded;
            bg.type = Image.Type.Sliced;
            bg.color = CreamCard;
            btn = obj.AddComponent<Button>();
            btn.targetGraphic = bg;

            Text txt = Txt("Label", obj.transform, font, label, 28, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(txt.rectTransform, 6, 4, 6, 4);

            dot = Img("CueDot", obj.transform, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_bar_fill.png"), new Vector2(0.88f, 0.80f), new Vector2(28f, 28f));
            dot.GetComponent<Image>().color = GoldHighlight;
            dot.SetActive(false);
        }

        private static StationController BuildStationCard(
            string name,
            Transform parent,
            Font font,
            Sprite rounded,
            Sprite barFill,
            StationType type,
            StationController.StationMode mode,
            string readyIngId,
            string displayName,
            float duration,
            string rawSprPath,
            string readySprPath,
            Vector2 anchor,
            Vector2 size)
        {
            GameObject card = Card(name, parent, rounded, CreamCard, anchor, size);
            Text title = Txt("Title", card.transform, font, displayName, 32, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Place(title.rectTransform, new Vector2(0.5f, 0.90f), new Vector2(size.x - 40f, 48f));

            GameObject cueBadge = Card("CueBadge", card.transform, rounded, GoldHighlight, new Vector2(0.78f, 0.72f), new Vector2(150f, 52f));
            Text cueText = Txt("CueText", cueBadge.transform, font, "FLIP!", 24, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(cueText.rectTransform, 4, 2, 4, 2);
            cueBadge.SetActive(false);

            // Drink Station live rising liquid fill + shimmering pour stream behind glass sheen!
            Image drinkLiquidFill = null;
            GameObject pourStreamObj = null;
            RectTransform pourStreamRt = null;
            GameObject cupFillLineObj = null;
            if (mode == StationController.StationMode.DrinkFillLine)
            {
                GameObject liquidObj = UI("DrinkLiquidFill", card.transform);
                Place(liquidObj.GetComponent<RectTransform>(), new Vector2(0.5f, 0.56f), new Vector2(82f, 108f));
                drinkLiquidFill = liquidObj.AddComponent<Image>();
                drinkLiquidFill.sprite = barFill;
                drinkLiquidFill.color = new Color(1f, 0.85f, 0.18f, 0.88f);
                drinkLiquidFill.type = Image.Type.Filled;
                drinkLiquidFill.fillMethod = Image.FillMethod.Vertical;
                drinkLiquidFill.fillOrigin = (int)Image.OriginVertical.Bottom;
                drinkLiquidFill.fillAmount = 0f;
                drinkLiquidFill.raycastTarget = false;

                pourStreamObj = Img("PourStream", card.transform, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/lemonade_stream.png"), new Vector2(0.5f, 0.74f), new Vector2(36f, 130f));
                pourStreamRt = pourStreamObj.GetComponent<RectTransform>();
                pourStreamObj.SetActive(false);
            }

            Image iconImg = Img("ItemIcon", card.transform, AssetDatabase.LoadAssetAtPath<Sprite>(rawSprPath), new Vector2(0.5f, 0.62f), new Vector2(250f, 195f)).GetComponent<Image>();

            if (mode == StationController.StationMode.DrinkFillLine)
            {
                cupFillLineObj = Img("CupFillLine", card.transform, barFill, new Vector2(0.5f, 0.66f), new Vector2(106f, 6f));
                cupFillLineObj.GetComponent<Image>().color = FreshGreen;
                cupFillLineObj.SetActive(true);
            }

            // Progress bar (+ visible green fill line marker for Drink Station!)
            GameObject barBg = Img("ProgressBg", card.transform, barFill, new Vector2(0.5f, 0.34f), new Vector2(size.x - 80f, 36f));
            barBg.GetComponent<Image>().color = new Color(0.86f, 0.82f, 0.74f, 1f);
            GameObject fillObj = UI("ProgressFill", barBg.transform);
            Stretch(fillObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.sprite = barFill;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 0f;

            if (mode == StationController.StationMode.DrinkFillLine)
            {
                GameObject marker = Img("FillLineMarker", barBg.transform, barFill, new Vector2(0.80f, 0.5f), new Vector2(10f, 48f));
                marker.GetComponent<Image>().color = FreshGreen;
            }

            Text status = Txt("StatusText", card.transform, font, "Tap button to start!", 22, FontStyle.Normal, WarmBrown, TextAnchor.MiddleCenter);
            Place(status.rectTransform, new Vector2(0.5f, 0.25f), new Vector2(size.x - 40f, 44f));

            Button actBtn = Btn("ActionButton", card.transform, font, rounded, "START", SunnyOrange, Color.white, 28, new Vector2(0.5f, 0.11f), new Vector2(size.x - 68f, 82f));
            Text actTxt = actBtn.GetComponentInChildren<Text>();

            StationController sc = card.AddComponent<StationController>();
            SerializedObject so = new SerializedObject(sc);
            so.FindProperty("stationType").enumValueIndex = (int)type;
            so.FindProperty("stationMode").enumValueIndex = (int)mode;
            so.FindProperty("readyIngredientId").stringValue = readyIngId;
            so.FindProperty("itemDisplayName").stringValue = displayName;
            so.FindProperty("cookDurationSeconds").floatValue = duration;
            so.FindProperty("actionButton").objectReferenceValue = actBtn;
            so.FindProperty("actionButtonText").objectReferenceValue = actTxt;
            so.FindProperty("actionButtonImage").objectReferenceValue = actBtn.GetComponent<Image>();
            so.FindProperty("progressFillImage").objectReferenceValue = fillImg;
            so.FindProperty("itemIconImage").objectReferenceValue = iconImg;
            so.FindProperty("statusText").objectReferenceValue = status;
            so.FindProperty("cueBadge").objectReferenceValue = cueBadge;
            so.FindProperty("cueBadgeText").objectReferenceValue = cueText;
            so.FindProperty("drinkLiquidFillImage").objectReferenceValue = drinkLiquidFill;
            so.FindProperty("pourStreamObject").objectReferenceValue = pourStreamObj;
            so.FindProperty("pourStreamRect").objectReferenceValue = pourStreamRt;
            so.FindProperty("cupFillLineObject").objectReferenceValue = cupFillLineObj;
            so.FindProperty("rawSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(rawSprPath);
            so.FindProperty("readySprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(readySprPath);
            so.ApplyModifiedPropertiesWithoutUndo();
            return sc;
        }

        private static IngredientData UpsertIngredient(string file, string id, string name, IngredientCategory cat, StationType st, bool cook, string sprPath, float offset)
        {
            string p = $"Assets/ScriptableObjects/Ingredients/{file}.asset";
            IngredientData a = AssetDatabase.LoadAssetAtPath<IngredientData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<IngredientData>(); AssetDatabase.CreateAsset(a, p); }
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(sprPath);
            a.ingredientId = id; a.displayName = name; a.category = cat; a.requiredPrepStation = st;
            a.requiresCooking = cook; a.trayIconSprite = spr; a.assemblySprite = spr; a.stackHeightOffset = offset;
            EditorUtility.SetDirty(a);
            return a;
        }

        private static RecipeData UpsertRecipe(string file, string id, string name, int price, bool combo, List<IngredientData> steps, List<RecipeData> sub, List<StationType> stations, string sprPath, int unlockLv, string desc)
        {
            string p = $"Assets/ScriptableObjects/Recipes/{file}.asset";
            RecipeData a = AssetDatabase.LoadAssetAtPath<RecipeData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<RecipeData>(); AssetDatabase.CreateAsset(a, p); }
            a.recipeId = id; a.worldId = "world_1_starter"; a.displayName = name; a.baseCoinPrice = price; a.isCombo = combo;
            a.requiredSteps = steps ?? new List<IngredientData>();
            a.comboSubRecipes = sub ?? new List<RecipeData>();
            a.usedStations = stations ?? new List<StationType>();
            a.finishedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(sprPath);
            a.unlockLevelNumber = unlockLv; a.friendlyDescription = desc;
            EditorUtility.SetDirty(a);
            return a;
        }

        private static CustomerData UpsertCustomer(string file, string id, string name, string sprBase, List<RecipeData> prefs)
        {
            string p = $"Assets/ScriptableObjects/Customers/{file}.asset";
            CustomerData a = AssetDatabase.LoadAssetAtPath<CustomerData>(p);
            if (a == null) { a = ScriptableObject.CreateInstance<CustomerData>(); AssetDatabase.CreateAsset(a, p); }
            a.customerId = id; a.displayName = name;
            a.idleSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Characters/{sprBase}.png");
            a.happySprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Characters/{sprBase}_happy.png");
            a.waitingSprite = a.idleSprite;
            a.basePatienceSeconds = 95f;
            a.preferredRecipes = prefs;
            a.bubbleTintColor = CreamCard;
            EditorUtility.SetDirty(a);
            return a;
        }

        private static IngredientData LoadIng(string file) => AssetDatabase.LoadAssetAtPath<IngredientData>($"Assets/ScriptableObjects/Ingredients/{file}.asset");
        private static RecipeData LoadRec(string file) => AssetDatabase.LoadAssetAtPath<RecipeData>($"Assets/ScriptableObjects/Recipes/{file}.asset");
        private static CustomerData LoadCust(string file) => AssetDatabase.LoadAssetAtPath<CustomerData>($"Assets/ScriptableObjects/Customers/{file}.asset");

        private static void SetObjectList<T>(SerializedProperty listProp, List<T> items) where T : Object
        {
            listProp.ClearArray();
            for (int i = 0; i < items.Count; i++)
            {
                listProp.InsertArrayElementAtIndex(i);
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static GameObject UI(string n, Transform p) { var go = new GameObject(n, typeof(RectTransform)); go.transform.SetParent(p, false); return go; }
        private static GameObject Img(string n, Transform p, Sprite s, Vector2 anchor, Vector2 sz)
        {
            var go = UI(n, p); Place(go.GetComponent<RectTransform>(), anchor, sz);
            var im = go.AddComponent<Image>(); im.sprite = s; im.preserveAspect = true; im.raycastTarget = false; return go;
        }
        private static GameObject Card(string n, Transform p, Sprite s, Color c, Vector2 anchor, Vector2 sz)
        {
            var go = UI(n, p); Place(go.GetComponent<RectTransform>(), anchor, sz);
            var im = go.AddComponent<Image>(); im.sprite = s; im.type = s != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go;
        }
        private static Button Btn(string n, Transform p, Font f, Sprite s, string label, Color bg, Color fg, int fs, Vector2 anchor, Vector2 sz)
        {
            var go = Card(n, p, s, bg, anchor, sz); var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>();
            var t = Txt("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter); Stretch(t.rectTransform, 8, 4, 8, 4); return b;
        }
        private static Text Txt(string n, Transform p, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al)
        {
            var go = UI(n, p); var t = go.AddComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t;
        }
        private static void Place(RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
        private static void Stretch(RectTransform rt, float l, float b, float r, float t) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); }
    }
}
