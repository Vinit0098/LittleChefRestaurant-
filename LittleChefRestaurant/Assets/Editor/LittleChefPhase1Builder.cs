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
    /// One-click Phase 1 vertical slice builder so beginners require zero manual Inspector wiring.
    /// Creates folders, original placeholder sprites, ScriptableObjects, prefabs, scenes, and build settings.
    /// </summary>
    public static class LittleChefPhase1Builder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmBrown = new Color(0.29f, 0.18f, 0.10f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);

        [MenuItem("Little Chef/Phase 1: Build Vertical Slice", false, 10)]
        public static void BuildPhase1VerticalSlice()
        {
            CreateProjectFolders();
            LittleChefPlaceholderArtGenerator.GenerateAllPhase1Sprites();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            }
            Sprite roundedSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");
            Sprite bubbleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_speech_bubble.png");

            // ScriptableObjects
            IngredientData bottomBun = CreateOrUpdateIngredient("Ingredient_BottomBun", "bun_bottom", "Bottom Bun",
                IngredientCategory.Bread, "Assets/Art/Ingredients/bun_bottom.png", 26f, new Color(0.93f, 0.67f, 0.30f));
            IngredientData lettuce = CreateOrUpdateIngredient("Ingredient_Lettuce", "lettuce", "Lettuce",
                IngredientCategory.Topping, "Assets/Art/Ingredients/lettuce.png", 22f, new Color(0.36f, 0.78f, 0.30f));
            IngredientData tomato = CreateOrUpdateIngredient("Ingredient_Tomato", "tomato", "Tomato",
                IngredientCategory.Topping, "Assets/Art/Ingredients/tomato.png", 22f, new Color(0.94f, 0.26f, 0.22f));
            IngredientData cheese = CreateOrUpdateIngredient("Ingredient_Cheese", "cheese", "Cheese",
                IngredientCategory.Cheese, "Assets/Art/Ingredients/cheese.png", 18f, new Color(1f, 0.82f, 0.16f));
            IngredientData cookedPatty = CreateOrUpdateIngredient("Ingredient_CookedPatty", "patty_cooked", "Cooked Patty",
                IngredientCategory.Protein, "Assets/Art/Ingredients/patty_cooked.png", 28f, new Color(0.49f, 0.25f, 0.13f));
            IngredientData topBun = CreateOrUpdateIngredient("Ingredient_TopBun", "bun_top", "Top Bun",
                IngredientCategory.Bread, "Assets/Art/Ingredients/bun_top.png", 34f, new Color(0.94f, 0.64f, 0.24f));

            // OVERRIDE 1: Burger = Bottom Bun -> Lettuce -> Tomato -> Cooked Patty -> Top Bun (NO cheese!)
            RecipeData burgerRecipe = CreateOrUpdateBurgerRecipe(bottomBun, lettuce, tomato, cookedPatty, topBun);
            CustomerData bennyBear = CreateOrUpdateBennyBear(burgerRecipe);

            // Flush newly created ScriptableObjects to disk before wiring them into prefabs/scenes.
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            bottomBun = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_BottomBun.asset");
            lettuce = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_Lettuce.asset");
            tomato = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_Tomato.asset");
            cheese = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_Cheese.asset");
            cookedPatty = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_CookedPatty.asset");
            topBun = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_TopBun.asset");
            burgerRecipe = AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Burger.asset");
            bennyBear = AssetDatabase.LoadAssetAtPath<CustomerData>("Assets/ScriptableObjects/Customers/Customer_BennyBear.asset");

            // Reusable Prefabs
            GameObject layerPrefab = CreateAssemblyLayerPrefab();
            GameObject ingredientBtnPrefab = CreateIngredientButtonPrefab(uiFont, roundedSprite);

            // Scenes
            BuildMainMenuScene(uiFont, roundedSprite);
            BuildRestaurantScene(
                uiFont,
                roundedSprite,
                bubbleSprite,
                layerPrefab,
                ingredientBtnPrefab,
                burgerRecipe,
                bennyBear,
                new List<IngredientData> { bottomBun, lettuce, tomato, cheese, cookedPatty, topBun }
            );

            // Register Build Settings
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(RestaurantScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Debug.Log("Little Chef Restaurant — Phase 1 Vertical Slice built successfully! Press Play to test.");
        }

        private static void CreateProjectFolders()
        {
            string[] folders =
            {
                "Assets/Art/Backgrounds",
                "Assets/Art/Characters",
                "Assets/Art/Food",
                "Assets/Art/Ingredients",
                "Assets/Art/Kitchen",
                "Assets/Art/UI",
                "Assets/Audio/Music",
                "Assets/Audio/SFX",
                "Assets/Animations",
                "Assets/Prefabs/Characters",
                "Assets/Prefabs/Decorations",
                "Assets/Prefabs/Food",
                "Assets/Prefabs/Stations",
                "Assets/Prefabs/UI",
                "Assets/Scenes",
                "Assets/ScriptableObjects/Achievements",
                "Assets/ScriptableObjects/Customers",
                "Assets/ScriptableObjects/Decorations",
                "Assets/ScriptableObjects/Ingredients",
                "Assets/ScriptableObjects/Levels",
                "Assets/ScriptableObjects/Recipes",
                "Assets/ScriptableObjects/Upgrades",
                "Assets/ScriptableObjects/Worlds",
                "Assets/Resources"
            };

            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
            }
        }

        private static IngredientData CreateOrUpdateIngredient(
            string assetName,
            string id,
            string displayName,
            IngredientCategory category,
            string spritePath,
            float stackOffset,
            Color tint)
        {
            string path = $"Assets/ScriptableObjects/Ingredients/{assetName}.asset";
            IngredientData asset = AssetDatabase.LoadAssetAtPath<IngredientData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<IngredientData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            asset.ingredientId = id;
            asset.displayName = displayName;
            asset.category = category;
            asset.requiredPrepStation = id == "patty_cooked" ? StationType.Stove : StationType.None;
            asset.requiresCooking = id == "patty_cooked";
            asset.trayIconSprite = spr;
            asset.assemblySprite = spr;
            asset.stackHeightOffset = stackOffset;
            asset.fallbackTint = tint;

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static RecipeData CreateOrUpdateBurgerRecipe(
            IngredientData bottomBun,
            IngredientData lettuce,
            IngredientData tomato,
            IngredientData cookedPatty,
            IngredientData topBun)
        {
            string path = "Assets/ScriptableObjects/Recipes/Recipe_Burger.asset";
            RecipeData asset = AssetDatabase.LoadAssetAtPath<RecipeData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<RecipeData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.recipeId = "burger";
            asset.worldId = "world_1_starter";
            asset.displayName = "Burger";
            asset.baseCoinPrice = 15;
            asset.isCombo = false;
            asset.requiredSteps = new List<IngredientData>
            {
                bottomBun,
                lettuce,
                tomato,
                cookedPatty,
                topBun
            };
            asset.usedStations = new List<StationType> { StationType.Counter, StationType.Stove };
            asset.finishedSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Food/food_burger.png");
            asset.unlockLevelNumber = 1;
            asset.friendlyDescription = "Bottom Bun, Lettuce, Tomato, Cooked Patty, Top Bun (no cheese!).";

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static CustomerData CreateOrUpdateBennyBear(RecipeData burgerRecipe)
        {
            string path = "Assets/ScriptableObjects/Customers/Customer_BennyBear.asset";
            CustomerData asset = AssetDatabase.LoadAssetAtPath<CustomerData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<CustomerData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.customerId = "benny_bear";
            asset.displayName = "Benny Bear";
            asset.idleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/customer_benny_bear.png");
            asset.happySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/customer_benny_bear_happy.png");
            asset.waitingSprite = asset.idleSprite;
            asset.basePatienceSeconds = 90f;
            asset.preferredRecipes = new List<RecipeData> { burgerRecipe };
            asset.bubbleTintColor = CreamCard;

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static GameObject CreateAssemblyLayerPrefab()
        {
            string path = "Assets/Prefabs/Food/AssemblyLayer.prefab";
            GameObject temp = new GameObject("AssemblyLayer", typeof(RectTransform), typeof(Image));
            Image img = temp.GetComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform rt = temp.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(280f, 130f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        private static GameObject CreateIngredientButtonPrefab(Font uiFont, Sprite roundedSprite)
        {
            string path = "Assets/Prefabs/UI/IngredientButton.prefab";
            GameObject root = new GameObject("IngredientButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(IngredientController));
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300f, 185f);

            Image bg = root.GetComponent<Image>();
            bg.sprite = roundedSprite;
            bg.type = Image.Type.Sliced;
            bg.color = CreamCard;

            Button btn = root.GetComponent<Button>();
            btn.targetGraphic = bg;

            GameObject iconObj = CreateChildUI("Icon", root.transform);
            RectTransform iconRt = iconObj.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.60f);
            iconRt.anchorMax = new Vector2(0.5f, 0.60f);
            iconRt.sizeDelta = new Vector2(220f, 108f);
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            Text label = CreateText("Label", root.transform, uiFont, "Ingredient", 28, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            RectTransform labelRt = label.rectTransform;
            labelRt.anchorMin = new Vector2(0.05f, 0.04f);
            labelRt.anchorMax = new Vector2(0.95f, 0.30f);
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            IngredientController ctrl = root.GetComponent<IngredientController>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("iconImage").objectReferenceValue = iconImg;
            so.FindProperty("labelText").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void BuildMainMenuScene(Font uiFont, Sprite roundedSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(1f, 0.94f, 0.82f, 1f));
            CreateNewInputSystemEventSystem();

            Canvas canvas = CreatePortraitCanvas("MainMenuCanvas");

            // Cozy striped wall background
            GameObject bgObj = CreateFullScreenImage("BackgroundWall", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Backgrounds/bg_wall_default.png"), Color.white);
            bgObj.GetComponent<Image>().preserveAspect = false;

            // Floating Logo Card
            GameObject logoCard = CreateCard("LogoCard", canvas.transform, roundedSprite, CreamCard,
                new Vector2(0.5f, 0.74f), new Vector2(880f, 290f));
            Text title = CreateText("TitleText", logoCard.transform, uiFont, "Little Chef\nRestaurant", 82, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(title.rectTransform, 24, 64, 24, 16);
            Text tagline = CreateText("TaglineText", logoCard.transform, uiFont, "Cook. Serve. Upgrade. Become a Master Chef!", 30, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleCenter);
            tagline.rectTransform.anchorMin = new Vector2(0.05f, 0.04f);
            tagline.rectTransform.anchorMax = new Vector2(0.95f, 0.28f);
            tagline.rectTransform.offsetMin = Vector2.zero;
            tagline.rectTransform.offsetMax = Vector2.zero;

            // Cute Preview Characters
            GameObject chefObj = CreateImageObj("ChefPreview", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/chef_idle.png"),
                new Vector2(0.32f, 0.44f), new Vector2(310f, 310f));
            chefObj.GetComponent<Image>().preserveAspect = true;

            GameObject bearObj = CreateImageObj("BennyPreview", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/customer_benny_bear_happy.png"),
                new Vector2(0.68f, 0.44f), new Vector2(290f, 290f));
            bearObj.GetComponent<Image>().preserveAspect = true;

            // Big Kid-Friendly Play Button
            Button playBtn = CreateButton("PlayButton", canvas.transform, uiFont, roundedSprite,
                "PLAY", FreshGreen, Color.white, 56, new Vector2(0.5f, 0.21f), new Vector2(540f, 150f));

            Text offlineNote = CreateText("OfflineBadge", canvas.transform, uiFont,
                "100% Offline  •  No Ads  •  Kid-Safe", 26, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            SetAnchored(offlineNote.rectTransform, new Vector2(0.5f, 0.09f), new Vector2(780f, 60f));

            // Wire MainMenuUI
            MainMenuUI menuUI = canvas.gameObject.AddComponent<MainMenuUI>();
            SerializedObject so = new SerializedObject(menuUI);
            so.FindProperty("playButton").objectReferenceValue = playBtn;
            so.FindProperty("logoRect").objectReferenceValue = logoCard.GetComponent<RectTransform>();
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void BuildRestaurantScene(
            Font uiFont,
            Sprite roundedSprite,
            Sprite bubbleSprite,
            GameObject layerPrefab,
            GameObject ingredientBtnPrefab,
            RecipeData burgerRecipe,
            CustomerData bennyBear,
            List<IngredientData> trayIngredients)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.98f, 0.92f, 0.80f, 1f));
            CreateNewInputSystemEventSystem();

            // Managers root
            GameObject managersRoot = new GameObject("Managers");
            EconomyManager economyMgr = managersRoot.AddComponent<EconomyManager>();
            OrderManager orderMgr = managersRoot.AddComponent<OrderManager>();
            CookingManager cookingMgr = managersRoot.AddComponent<CookingManager>();
            UIManager uiMgr = managersRoot.AddComponent<UIManager>();
            GameManager gameMgr = managersRoot.AddComponent<GameManager>();

            Canvas canvas = CreatePortraitCanvas("RestaurantCanvas");

            // Background Wall
            GameObject bgObj = CreateFullScreenImage("BackgroundWall", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Backgrounds/bg_wall_default.png"), Color.white);
            bgObj.GetComponent<Image>().preserveAspect = false;

            // --- TOP BAR (Coins + Menu) ---
            GameObject coinBadge = CreateCard("CoinBadge", canvas.transform, roundedSprite, CreamCard,
                new Vector2(0.24f, 0.94f), new Vector2(360f, 96f));
            GameObject coinIcon = CreateImageObj("CoinIcon", coinBadge.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_coin.png"),
                new Vector2(0.18f, 0.5f), new Vector2(68f, 68f));
            coinIcon.GetComponent<Image>().preserveAspect = true;
            Text coinsText = CreateText("CoinsText", coinBadge.transform, uiFont, "Coins: 0", 36, FontStyle.Bold, WarmBrown, TextAnchor.MiddleLeft);
            coinsText.rectTransform.anchorMin = new Vector2(0.32f, 0f);
            coinsText.rectTransform.anchorMax = new Vector2(0.95f, 1f);
            coinsText.rectTransform.offsetMin = Vector2.zero;
            coinsText.rectTransform.offsetMax = Vector2.zero;

            Button menuBtn = CreateButton("MenuButton", canvas.transform, uiFont, roundedSprite,
                "Menu", SoftBlue, Color.white, 32, new Vector2(0.84f, 0.94f), new Vector2(210f, 90f));

            // --- CUSTOMER & CHEF AREA ---
            GameObject diningArea = CreateChildUI("DiningArea", canvas.transform);
            RectTransform diningRt = diningArea.GetComponent<RectTransform>();
            diningRt.anchorMin = new Vector2(0f, 0.58f);
            diningRt.anchorMax = new Vector2(1f, 0.89f);
            diningRt.offsetMin = Vector2.zero;
            diningRt.offsetMax = Vector2.zero;

            // Chef behind counter (left)
            GameObject chefImgObj = CreateImageObj("ChefAvatar", diningArea.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/chef_idle.png"),
                new Vector2(0.20f, 0.42f), new Vector2(240f, 240f));
            chefImgObj.GetComponent<Image>().preserveAspect = true;

            // Benny Bear Customer (center-left)
            GameObject bennyRoot = CreateChildUI("BennyBearCustomer", diningArea.transform);
            SetAnchored(bennyRoot.GetComponent<RectTransform>(), new Vector2(0.54f, 0.44f), new Vector2(260f, 290f));
            GameObject bearImgObj = CreateImageObj("CharacterImage", bennyRoot.transform,
                bennyBear.idleSprite, new Vector2(0.5f, 0.56f), new Vector2(230f, 230f));
            Image bearImage = bearImgObj.GetComponent<Image>();
            bearImage.preserveAspect = true;
            Text customerName = CreateText("CustomerName", bennyRoot.transform, uiFont, bennyBear.displayName, 26, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            SetAnchored(customerName.rectTransform, new Vector2(0.5f, 0.06f), new Vector2(260f, 44f));

            // Speech Bubble showing Burger Order (right of Benny Bear)
            GameObject bubbleObj = CreateCard("OrderBubble", diningArea.transform, bubbleSprite, CreamCard,
                new Vector2(0.82f, 0.58f), new Vector2(280f, 240f));
            GameObject orderFoodObj = CreateImageObj("OrderFoodIcon", bubbleObj.transform,
                burgerRecipe.finishedSprite, new Vector2(0.5f, 0.64f), new Vector2(145f, 130f));
            Image orderFoodImg = orderFoodObj.GetComponent<Image>();
            orderFoodImg.preserveAspect = true;
            Text orderLabel = CreateText("OrderLabel", bubbleObj.transform, uiFont, "1x Burger\n+15 coins", 26, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            orderLabel.rectTransform.anchorMin = new Vector2(0.06f, 0.06f);
            orderLabel.rectTransform.anchorMax = new Vector2(0.94f, 0.36f);
            orderLabel.rectTransform.offsetMin = Vector2.zero;
            orderLabel.rectTransform.offsetMax = Vector2.zero;

            CustomerController customerCtrl = bennyRoot.AddComponent<CustomerController>();
            SerializedObject customerSO = new SerializedObject(customerCtrl);
            customerSO.FindProperty("characterImage").objectReferenceValue = bearImage;
            customerSO.FindProperty("orderBubbleRoot").objectReferenceValue = bubbleObj;
            customerSO.FindProperty("orderFoodIcon").objectReferenceValue = orderFoodImg;
            customerSO.FindProperty("orderLabelText").objectReferenceValue = orderLabel;
            customerSO.FindProperty("customerNameText").objectReferenceValue = customerName;
            customerSO.ApplyModifiedPropertiesWithoutUndo();

            // Wooden Counter Divider (sits right beneath Chef & Benny Bear)
            GameObject counterObj = CreateImageObj("KitchenCounter", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Kitchen/station_counter.png"),
                new Vector2(0.5f, 0.605f), new Vector2(1080f, 120f));
            counterObj.GetComponent<Image>().preserveAspect = false;

            // --- RECIPE CHECKLIST & FRIENDLY HINT STRIP ---
            GameObject stepsCard = CreateCard("OrderStepsCard", canvas.transform, roundedSprite, CreamCard,
                new Vector2(0.5f, 0.540f), new Vector2(990f, 104f));
            Text orderStepsText = CreateText("OrderStepsText", stepsCard.transform, uiFont,
                "Burger Recipe:", 24, FontStyle.Normal, WarmBrown, TextAnchor.MiddleCenter);
            orderStepsText.supportRichText = true;
            Stretch(orderStepsText.rectTransform, 18, 8, 18, 8);

            GameObject hintCard = CreateCard("HintBanner", canvas.transform, roundedSprite, new Color(1f, 0.96f, 0.82f, 1f),
                new Vector2(0.5f, 0.474f), new Vector2(990f, 84f));
            Image hintBg = hintCard.GetComponent<Image>();
            Text hintText = CreateText("HintText", hintCard.transform, uiFont,
                "Tap Bottom Bun first!", 29, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            Stretch(hintText.rectTransform, 20, 8, 20, 8);

            // --- ASSEMBLY PLATE ---
            GameObject plateObj = CreateImageObj("AssemblyPlate", canvas.transform,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Kitchen/plate_assembly.png"),
                new Vector2(0.5f, 0.365f), new Vector2(480f, 195f));
            GameObject layerContainer = CreateChildUI("LayerContainer", plateObj.transform);
            Stretch(layerContainer.GetComponent<RectTransform>(), 0, 0, 0, 0);

            AssemblyPlate plate = plateObj.AddComponent<AssemblyPlate>();
            SerializedObject plateSO = new SerializedObject(plate);
            plateSO.FindProperty("layerContainer").objectReferenceValue = layerContainer.GetComponent<RectTransform>();
            plateSO.FindProperty("layerPrefab").objectReferenceValue = layerPrefab;
            plateSO.FindProperty("baseStartY").floatValue = 16f;
            plateSO.FindProperty("layerSize").vector2Value = new Vector2(290f, 145f);
            plateSO.ApplyModifiedPropertiesWithoutUndo();

            // --- INGREDIENT TRAY (2 rows x 3 columns, big touch targets) ---
            GameObject trayObj = CreateCard("IngredientTray", canvas.transform, roundedSprite, new Color(0.95f, 0.87f, 0.72f, 1f),
                new Vector2(0.5f, 0.192f), new Vector2(1010f, 410f));
            GridLayoutGroup grid = trayObj.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(300f, 170f);
            grid.spacing = new Vector2(20f, 18f);
            grid.padding = new RectOffset(32, 32, 24, 24);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;

            foreach (IngredientData ingredient in trayIngredients)
            {
                GameObject btnObj = PrefabUtility.InstantiatePrefab(ingredientBtnPrefab, trayObj.transform) as GameObject;
                if (btnObj == null) continue;
                btnObj.name = $"Btn_{ingredient.ingredientId}";
                IngredientController ingCtrl = btnObj.GetComponent<IngredientController>();
                SerializedObject ingSO = new SerializedObject(ingCtrl);
                ingSO.FindProperty("ingredientData").objectReferenceValue = ingredient;
                ingSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
                Image iconImg = ingSO.FindProperty("iconImage").objectReferenceValue as Image;
                Text labelTxt = ingSO.FindProperty("labelText").objectReferenceValue as Text;
                ingSO.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(ingCtrl);

                if (iconImg != null && ingredient.trayIconSprite != null)
                {
                    iconImg.sprite = ingredient.trayIconSprite;
                    iconImg.preserveAspect = true;
                    EditorUtility.SetDirty(iconImg);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(iconImg);
                }

                if (labelTxt != null)
                {
                    labelTxt.text = ingredient.displayName;
                    EditorUtility.SetDirty(labelTxt);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(labelTxt);
                }
            }

            // --- ACTION BUTTONS (Clear + Serve) ---
            Button clearBtn = CreateButton("ClearPlateButton", canvas.transform, uiFont, roundedSprite,
                "Clear Plate", SunnyOrange, Color.white, 34, new Vector2(0.24f, 0.055f), new Vector2(340f, 108f));
            Button serveBtn = CreateButton("ServeButton", canvas.transform, uiFont, roundedSprite,
                "SERVE!", new Color(0.62f, 0.67f, 0.70f, 1f), Color.white, 44, new Vector2(0.68f, 0.055f), new Vector2(490f, 114f));
            Image serveImg = serveBtn.GetComponent<Image>();

            // --- CELEBRATION OVERLAY (Hidden until served) ---
            GameObject celebPanel = CreateFullScreenImage("CelebrationPanel", canvas.transform, null, new Color(0.14f, 0.10f, 0.06f, 0.62f));
            GameObject celebCard = CreateCard("CelebrationCard", celebPanel.transform, roundedSprite, CreamCard,
                new Vector2(0.5f, 0.50f), new Vector2(820f, 520f));
            GameObject celebBurger = CreateImageObj("CelebrationBurger", celebCard.transform,
                burgerRecipe.finishedSprite, new Vector2(0.5f, 0.72f), new Vector2(210f, 200f));
            celebBurger.GetComponent<Image>().preserveAspect = true;
            Text celebText = CreateText("CelebrationText", celebCard.transform, uiFont,
                "Yum! Benny Bear loved your Burger!\n+15 Gold Coins", 38, FontStyle.Bold, WarmBrown, TextAnchor.MiddleCenter);
            SetAnchored(celebText.rectTransform, new Vector2(0.5f, 0.42f), new Vector2(740f, 130f));
            Button newOrderBtn = CreateButton("NewOrderButton", celebCard.transform, uiFont, roundedSprite,
                "New Order", FreshGreen, Color.white, 36, new Vector2(0.30f, 0.16f), new Vector2(300f, 102f));
            Button celebMenuBtn = CreateButton("MainMenuButton", celebCard.transform, uiFont, roundedSprite,
                "Main Menu", SoftBlue, Color.white, 36, new Vector2(0.70f, 0.16f), new Vector2(300f, 102f));
            celebPanel.SetActive(false);

            // --- WIRE HUD + MANAGERS ---
            GameplayHUD hud = canvas.gameObject.AddComponent<GameplayHUD>();
            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("gameManager").objectReferenceValue = gameMgr;
            hudSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
            hudSO.FindProperty("coinsText").objectReferenceValue = coinsText;
            hudSO.FindProperty("coinsBadgeRect").objectReferenceValue = coinBadge.GetComponent<RectTransform>();
            hudSO.FindProperty("menuButton").objectReferenceValue = menuBtn;
            hudSO.FindProperty("orderStepsText").objectReferenceValue = orderStepsText;
            hudSO.FindProperty("hintText").objectReferenceValue = hintText;
            hudSO.FindProperty("hintBackground").objectReferenceValue = hintBg;
            hudSO.FindProperty("serveButton").objectReferenceValue = serveBtn;
            hudSO.FindProperty("serveButtonImage").objectReferenceValue = serveImg;
            hudSO.FindProperty("clearPlateButton").objectReferenceValue = clearBtn;
            hudSO.FindProperty("celebrationPanel").objectReferenceValue = celebPanel;
            hudSO.FindProperty("celebrationText").objectReferenceValue = celebText;
            hudSO.FindProperty("newOrderButton").objectReferenceValue = newOrderBtn;
            hudSO.FindProperty("celebrationMenuButton").objectReferenceValue = celebMenuBtn;
            hudSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject uiSO = new SerializedObject(uiMgr);
            uiSO.FindProperty("gameplayHUD").objectReferenceValue = hud;
            uiSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject orderSO = new SerializedObject(orderMgr);
            orderSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            orderSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject cookSO = new SerializedObject(cookingMgr);
            cookSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            cookSO.FindProperty("assemblyPlate").objectReferenceValue = plate;
            cookSO.FindProperty("activeCustomer").objectReferenceValue = customerCtrl;
            cookSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject gameSO = new SerializedObject(gameMgr);
            gameSO.FindProperty("economyManager").objectReferenceValue = economyMgr;
            gameSO.FindProperty("orderManager").objectReferenceValue = orderMgr;
            gameSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
            gameSO.FindProperty("activeCustomer").objectReferenceValue = customerCtrl;
            gameSO.FindProperty("uiManager").objectReferenceValue = uiMgr;
            gameSO.FindProperty("starterCustomerData").objectReferenceValue = bennyBear;
            gameSO.FindProperty("starterRecipeData").objectReferenceValue = burgerRecipe;
            gameSO.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static void CreateCamera(Color bgColor)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = bgColor;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            camObj.AddComponent<AudioListener>();
        }

        private static void CreateNewInputSystemEventSystem()
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            InputSystemUIInputModule uiModule = esObj.AddComponent<InputSystemUIInputModule>();
            uiModule.AssignDefaultActions();
        }

        private static Canvas CreatePortraitCanvas(string name)
        {
            GameObject obj = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static GameObject CreateChildUI(string name, Transform parent)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            return obj;
        }

        private static GameObject CreateFullScreenImage(string name, Transform parent, Sprite sprite, Color tint)
        {
            GameObject obj = CreateChildUI(name, parent);
            Stretch(obj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            Image img = obj.AddComponent<Image>();
            img.sprite = sprite;
            img.color = tint;
            return obj;
        }

        private static GameObject CreateImageObj(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 size)
        {
            GameObject obj = CreateChildUI(name, parent);
            SetAnchored(obj.GetComponent<RectTransform>(), anchor, size);
            Image img = obj.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return obj;
        }

        private static GameObject CreateCard(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 size)
        {
            GameObject obj = CreateChildUI(name, parent);
            SetAnchored(obj.GetComponent<RectTransform>(), anchor, size);
            Image img = obj.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return obj;
        }

        private static Button CreateButton(
            string name,
            Transform parent,
            Font font,
            Sprite sprite,
            string label,
            Color bgColor,
            Color textColor,
            int fontSize,
            Vector2 anchor,
            Vector2 size)
        {
            GameObject obj = CreateCard(name, parent, sprite, bgColor, anchor, size);
            Button btn = obj.AddComponent<Button>();
            btn.targetGraphic = obj.GetComponent<Image>();

            Text txt = CreateText("Label", obj.transform, font, label, fontSize, FontStyle.Bold, textColor, TextAnchor.MiddleCenter);
            Stretch(txt.rectTransform, 12, 8, 12, 8);
            return btn;
        }

        private static Text CreateText(
            string name,
            Transform parent,
            Font font,
            string content,
            int fontSize,
            FontStyle style,
            Color color,
            TextAnchor align)
        {
            GameObject obj = CreateChildUI(name, parent);
            Text text = obj.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = align;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static void SetAnchored(RectTransform rt, Vector2 anchor, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }

        private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }
    }
}
