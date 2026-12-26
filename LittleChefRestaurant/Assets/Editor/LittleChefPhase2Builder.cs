using System.Collections.Generic;
using System.IO;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Automates Phase 2: Android Portrait PlayerSettings, offline permission hygiene,
    /// responsive SafeArea scene wiring, and one-click USB test APK builds.
    /// </summary>
    public static class LittleChefPhase2Builder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private const string AndroidApkPath = "Builds/Android/LittleChefRestaurant_Test.apk";

        [MenuItem("Little Chef/Phase 2: Apply Android & Safe Area Setup", false, 20)]
        public static void ApplyAndroidAndSafeAreaSetup()
        {
            ConfigureAndroidPlayerSettings();
            LittleChefPlaceholderArtGenerator.GenerateAllPhase1Sprites();
            UpgradeSceneWithSafeArea(MainMenuScenePath, "MainMenuCanvas", new[] { "BackgroundWall" });
            UpgradeSceneWithSafeArea(RestaurantScenePath, "RestaurantCanvas", new[] { "BackgroundWall", "CelebrationPanel" });

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(RestaurantScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

            Debug.Log("Little Chef Restaurant — Phase 2 Android Portrait & Safe Area setup complete!");
        }

        [MenuItem("Little Chef/Phase 2: Build Android Debug APK (USB Test)", false, 21)]
        public static void BuildAndroidDebugApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                EditorUtility.DisplayDialog(
                    "Android Module Missing",
                    "Android Build Support is not installed for this Unity version. Install it in Unity Hub → Installs → Add Modules → Android Build Support.",
                    "OK"
                );
                return;
            }

            // Only update PlayerSettings (NEVER re-run Phase 2 scene reparenting over Phases 3-7 / Options A-D!)
            ConfigureAndroidPlayerSettings();

            string dir = Path.GetDirectoryName(AndroidApkPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainMenuScenePath, RestaurantScenePath },
                locationPathName = AndroidApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                string fullPath = Path.GetFullPath(AndroidApkPath);
                Debug.Log($"Android Test APK built successfully: {fullPath} ({report.summary.totalSize / (1024 * 1024):0.0} MB)");
                EditorUtility.RevealInFinder(fullPath);
            }
            else
            {
                Debug.LogError($"Android Test APK build finished with result: {report.summary.result}. Check Console above for details.");
            }
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.companyName = "LittleChefStudio";
            PlayerSettings.productName = "Little Chef Restaurant";
            PlayerSettings.bundleVersion = "1.0";

            // Lock to Portrait ONLY
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Default portrait preview window size
            PlayerSettings.defaultScreenWidth = 1080;
            PlayerSettings.defaultScreenHeight = 1920;

            // Android-specific offline, safe-area & modern device baseline
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littlechef.restaurant");
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            QualitySettings.vSyncCount = 0;
        }

        private static void UpgradeSceneWithSafeArea(string scenePath, string canvasName, string[] fullBleedChildNames)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"Scene not found: {scenePath}. Run Phase 1 builder first.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            GameObject canvasObj = GameObject.Find(canvasName);
            if (canvasObj == null)
            {
                Debug.LogWarning($"Canvas '{canvasName}' not found in {scenePath}.");
                return;
            }

            // Ensure ResponsiveCanvasScaler is attached for tall phones & tablets.
            if (canvasObj.GetComponent<ResponsiveCanvasScaler>() == null)
            {
                canvasObj.AddComponent<ResponsiveCanvasScaler>();
            }

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080f, 1920f);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0f;
            }

            Transform canvasTransform = canvasObj.transform;
            Transform existingSafeArea = canvasTransform.Find("SafeAreaRoot");
            GameObject safeAreaObj;

            if (existingSafeArea != null)
            {
                safeAreaObj = existingSafeArea.gameObject;
            }
            else
            {
                safeAreaObj = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaFitter));
                safeAreaObj.transform.SetParent(canvasTransform, false);
            }

            if (safeAreaObj.GetComponent<SafeAreaFitter>() == null)
            {
                safeAreaObj.AddComponent<SafeAreaFitter>();
            }

            RectTransform safeRt = safeAreaObj.GetComponent<RectTransform>();
            safeRt.anchorMin = Vector2.zero;
            safeRt.anchorMax = Vector2.one;
            safeRt.offsetMin = Vector2.zero;
            safeRt.offsetMax = Vector2.zero;

            HashSet<string> stayFullBleed = new HashSet<string>(fullBleedChildNames);

            // Snapshot direct children before reparenting (idempotent: skips SafeAreaRoot itself).
            List<Transform> childrenToMove = new List<Transform>();
            for (int i = 0; i < canvasTransform.childCount; i++)
            {
                Transform child = canvasTransform.GetChild(i);
                if (child == safeAreaObj.transform) continue;
                if (stayFullBleed.Contains(child.name)) continue;
                childrenToMove.Add(child);
            }

            foreach (Transform child in childrenToMove)
            {
                // Preserve local/anchor setup cleanly while moving under SafeAreaRoot.
                child.SetParent(safeAreaObj.transform, false);
            }

            // Ensure background stays behind SafeAreaRoot and overlays stay in front.
            Transform bg = canvasTransform.Find("BackgroundWall");
            if (bg != null)
            {
                bg.SetAsFirstSibling();
                safeAreaObj.transform.SetSiblingIndex(1);
            }

            Transform celeb = canvasTransform.Find("CelebrationPanel");
            if (celeb != null)
            {
                celeb.SetAsLastSibling();
            }

            // Tune vertical anchors inside SafeAreaRoot so tall notched phones keep clean gaps everywhere.
            SetVerticalAnchor(safeAreaObj.transform, "KitchenCounter", 0.605f, 110f, stretchHorizontal: true);
            SetVerticalAnchor(safeAreaObj.transform, "OrderStepsCard", 0.548f, 112f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "HintBanner", 0.478f, 82f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "AssemblyPlate", 0.365f, 195f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "IngredientTray", 0.215f, 380f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "ClearPlateButton", 0.060f, 104f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "ServeButton", 0.060f, 108f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "CoinBadge", 0.935f, 92f, stretchHorizontal: false);
            SetVerticalAnchor(safeAreaObj.transform, "MenuButton", 0.935f, 88f, stretchHorizontal: false);

            Transform tray = safeAreaObj.transform.Find("IngredientTray");
            if (tray != null)
            {
                GridLayoutGroup grid = tray.GetComponent<GridLayoutGroup>();
                if (grid != null)
                {
                    grid.cellSize = new Vector2(300f, 160f);
                    grid.spacing = new Vector2(20f, 16f);
                    grid.padding = new RectOffset(32, 32, 20, 20);
                }
            }

            if (scenePath == RestaurantScenePath)
            {
                RepairRestaurantAssetReferences();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void RepairRestaurantAssetReferences()
        {
            CustomerData benny = AssetDatabase.LoadAssetAtPath<CustomerData>("Assets/ScriptableObjects/Customers/Customer_BennyBear.asset");
            RecipeData burger = AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Burger.asset");

            GameManager gameMgr = Object.FindAnyObjectByType<GameManager>();
            if (gameMgr != null)
            {
                SerializedObject gameSO = new SerializedObject(gameMgr);
                if (benny != null) gameSO.FindProperty("starterCustomerData").objectReferenceValue = benny;
                if (burger != null) gameSO.FindProperty("starterRecipeData").objectReferenceValue = burger;
                gameSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gameMgr);
            }

            // Center & ground the Burger cleanly inside the white porcelain well of the plate.
            AssemblyPlate plate = Object.FindAnyObjectByType<AssemblyPlate>();
            if (plate != null)
            {
                RectTransform plateRt = plate.GetComponent<RectTransform>();
                if (plateRt != null)
                {
                    plateRt.sizeDelta = new Vector2(480f, 195f);
                }

                SerializedObject plateSO = new SerializedObject(plate);
                plateSO.FindProperty("baseStartY").floatValue = 16f;
                plateSO.FindProperty("layerSize").vector2Value = new Vector2(290f, 145f);
                plateSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(plate);
            }

            // Keep ingredient stack heights snug so the finished burger sits solidly on the plate.
            var stackHeights = new Dictionary<string, float>
            {
                { "Assets/ScriptableObjects/Ingredients/Ingredient_BottomBun.asset", 24f },
                { "Assets/ScriptableObjects/Ingredients/Ingredient_Lettuce.asset", 20f },
                { "Assets/ScriptableObjects/Ingredients/Ingredient_Tomato.asset", 20f },
                { "Assets/ScriptableObjects/Ingredients/Ingredient_Cheese.asset", 16f },
                { "Assets/ScriptableObjects/Ingredients/Ingredient_CookedPatty.asset", 28f },
                { "Assets/ScriptableObjects/Ingredients/Ingredient_TopBun.asset", 32f }
            };
            foreach (var kvp in stackHeights)
            {
                IngredientData ingAsset = AssetDatabase.LoadAssetAtPath<IngredientData>(kvp.Key);
                if (ingAsset != null)
                {
                    ingAsset.stackHeightOffset = kvp.Value;
                    EditorUtility.SetDirty(ingAsset);
                }
            }
            AssetDatabase.SaveAssets();

            CookingManager cookingMgr = Object.FindAnyObjectByType<CookingManager>();
            var ingredientPaths = new Dictionary<string, string>
            {
                { "Btn_bun_bottom", "Assets/ScriptableObjects/Ingredients/Ingredient_BottomBun.asset" },
                { "Btn_lettuce", "Assets/ScriptableObjects/Ingredients/Ingredient_Lettuce.asset" },
                { "Btn_tomato", "Assets/ScriptableObjects/Ingredients/Ingredient_Tomato.asset" },
                { "Btn_cheese", "Assets/ScriptableObjects/Ingredients/Ingredient_Cheese.asset" },
                { "Btn_patty_cooked", "Assets/ScriptableObjects/Ingredients/Ingredient_CookedPatty.asset" },
                { "Btn_bun_top", "Assets/ScriptableObjects/Ingredients/Ingredient_TopBun.asset" }
            };

            IngredientController[] buttons = Object.FindObjectsByType<IngredientController>(FindObjectsInactive.Include);
            foreach (IngredientController ctrl in buttons)
            {
                if (!ingredientPaths.TryGetValue(ctrl.gameObject.name, out string assetPath))
                {
                    continue;
                }

                IngredientData data = AssetDatabase.LoadAssetAtPath<IngredientData>(assetPath);
                if (data == null)
                {
                    continue;
                }

                SerializedObject ingSO = new SerializedObject(ctrl);
                ingSO.FindProperty("ingredientData").objectReferenceValue = data;
                if (cookingMgr != null)
                {
                    ingSO.FindProperty("cookingManager").objectReferenceValue = cookingMgr;
                }

                Image iconImg = ingSO.FindProperty("iconImage").objectReferenceValue as Image;
                Text labelTxt = ingSO.FindProperty("labelText").objectReferenceValue as Text;
                ingSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(ctrl);
                PrefabUtility.RecordPrefabInstancePropertyModifications(ctrl);

                if (iconImg != null && data.trayIconSprite != null)
                {
                    iconImg.sprite = data.trayIconSprite;
                    iconImg.preserveAspect = true;
                    EditorUtility.SetDirty(iconImg);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(iconImg);
                }

                if (labelTxt != null)
                {
                    labelTxt.text = data.displayName;
                    EditorUtility.SetDirty(labelTxt);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(labelTxt);
                }
            }
        }

        private static void SetVerticalAnchor(Transform parent, string childName, float anchorY, float height, bool stretchHorizontal)
        {
            Transform child = parent.Find(childName);
            if (child == null) return;
            RectTransform rt = child.GetComponent<RectTransform>();
            if (rt == null) return;

            if (stretchHorizontal)
            {
                rt.anchorMin = new Vector2(0f, anchorY);
                rt.anchorMax = new Vector2(1f, anchorY);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(0f, height);
            }
            else
            {
                float anchorX = rt.anchorMin.x;
                float width = rt.sizeDelta.x;
                rt.anchorMin = new Vector2(anchorX, anchorY);
                rt.anchorMax = new Vector2(anchorX, anchorY);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(width, height);
            }
        }
    }
}
