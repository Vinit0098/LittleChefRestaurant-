using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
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
    /// Version 2.0 Step 2: Builds the Unified One-Platform Real Kitchen in Restaurant.unity!
    /// All 4 real kitchen zones (Grill Stove, Deep Fryer, Drink Dispenser, Butcher-Block Prep Plate)
    /// are live on screen together — ZERO hidden tabs!
    /// Non-destructive: preserves all Levels 1-30, Wardrobe, Upgrades, Decorations, Daily Goal & DEV menu.
    /// </summary>
    public static class LittleChefV2KitchenBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private const string CafeBackdropPath = "Assets/Art/Kitchen/kitchen_cafe_backdrop.png";
        private const string GrillPath = "Assets/Art/Kitchen/kitchen_grill_stove.png";
        private const string FryerPath = "Assets/Art/Kitchen/kitchen_deep_fryer.png";
        private const string DrinkPath = "Assets/Art/Kitchen/kitchen_drink_dispenser.png";
        private const string PrepCounterPath = "Assets/Art/Kitchen/kitchen_prep_counter.png";

        private static readonly Color WarmEspresso = new Color(0.26f, 0.14f, 0.06f, 1f);
        private static readonly Color SteelTrayBg = new Color(0.76f, 0.80f, 0.84f, 0.96f);
        private static readonly Color SteelTrayBorder = new Color(0.46f, 0.50f, 0.56f, 1f);

        [MenuItem("Little Chef/Version 2.0/Step 2: Build Unified Real Kitchen", false, 110)]
        public static void BuildUnifiedKitchen()
        {
            Sprite backdropSpr = ImportKitchenSprite(CafeBackdropPath, maxSize: 2048);
            Sprite grillSpr = ImportKitchenSprite(GrillPath, maxSize: 1024);
            Sprite fryerSpr = ImportKitchenSprite(FryerPath, maxSize: 1024);
            Sprite drinkSpr = ImportKitchenSprite(DrinkPath, maxSize: 1024);
            Sprite counterSpr = ImportKitchenSprite(PrepCounterPath, maxSize: 1024);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null)
            {
                Debug.LogError("RestaurantCanvas not found!");
                return;
            }
            Transform safeRoot = canvasTr.Find("SafeAreaRoot") ?? canvasTr;

            // 1. Real cozy sunlit cafe wall backdrop (full-bleed behind SafeAreaRoot!)
            Transform bgWall = canvasTr.Find("BackgroundWall");
            if (bgWall != null && backdropSpr != null)
            {
                Image bgImg = bgWall.GetComponent<Image>();
                if (bgImg != null)
                {
                    bgImg.sprite = backdropSpr;
                    bgImg.color = Color.white;
                    bgImg.preserveAspect = false;
                    bgImg.type = Image.Type.Simple;
                }
            }

            // 2. Replace flat KitchenCounter beam with subtle honey-oak counter top under animals
            Transform oldCounterBeam = safeRoot.Find("KitchenCounter");
            if (oldCounterBeam != null && counterSpr != null)
            {
                Image cImg = oldCounterBeam.GetComponent<Image>();
                if (cImg != null)
                {
                    cImg.sprite = counterSpr;
                    cImg.color = Color.white;
                    cImg.preserveAspect = false;
                }
                RectTransform crt = oldCounterBeam.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0f, 0.630f);
                crt.anchorMax = new Vector2(1f, 0.630f);
                crt.sizeDelta = new Vector2(0f, 92f);
                crt.anchoredPosition = Vector2.zero;
            }

            // 3. Hide old tab bar (no more hidden switching!)
            Transform tabBar = safeRoot.Find("StationTabBar");
            if (tabBar != null)
            {
                tabBar.gameObject.SetActive(false);
            }

            // 4. Tighten OrderSteps & HintBanner nicely to give the real kitchen maximum breathing room!
            SetBannerRect(safeRoot.Find("OrderStepsCard"), 0.566f, 980f, 88f);
            SetBannerRect(safeRoot.Find("HintBanner"), 0.510f, 980f, 56f);

            // 5. Expand unified StationWorkspace (all 4 real kitchen zones visible simultaneously!)
            Transform workspace = safeRoot.Find("StationWorkspace");
            if (workspace == null)
            {
                Debug.LogError("StationWorkspace not found in Restaurant.unity!");
                return;
            }
            RectTransform wRt = workspace.GetComponent<RectTransform>();
            wRt.anchorMin = new Vector2(0f, 0.098f);
            wRt.anchorMax = new Vector2(1f, 0.482f);
            wRt.offsetMin = Vector2.zero;
            wRt.offsetMax = Vector2.zero;

            // Clean up any prior v2 backdrop props so re-running is 100% idempotent!
            DestroyChild(workspace, "V2_GrillBackdrop");
            DestroyChild(workspace, "V2_FryerBackdrop");
            DestroyChild(workspace, "V2_DrinkBackdrop");
            DestroyChild(workspace, "V2_PrepCounterBackdrop");
            DestroyChild(workspace, "V2_KitchenFloorBacking");

            // Soft warm kitchen countertop shadow backing behind the real equipment row
            GameObject backPlane = CreateImg("V2_KitchenFloorBacking", workspace, rounded, new Color(0.95f, 0.89f, 0.78f, 0.82f), false);
            RectTransform bpRt = backPlane.GetComponent<RectTransform>();
            bpRt.anchorMin = new Vector2(0.01f, 0.355f);
            bpRt.anchorMax = new Vector2(0.99f, 0.992f);
            bpRt.offsetMin = Vector2.zero; bpRt.offsetMax = Vector2.zero;
            backPlane.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
            backPlane.transform.SetAsFirstSibling();

            // 6. Enable unifiedMode on KitchenController!
            KitchenController kc = Object.FindAnyObjectByType<KitchenController>(FindObjectsInactive.Include);
            if (kc != null)
            {
                SerializedObject kcSO = new SerializedObject(kc);
                kcSO.FindProperty("unifiedMode").boolValue = true;
                kcSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(kc);
            }

            // 7. Re-layout the 4 real kitchen zones inside StationWorkspace!
            //    Row A (y = 0.60..0.99): Grill Stove (left 46%) | Deep Fryer (mid 27%) | Lemonade Dispenser (right 27%)
            //    Row B (y = 0.345..0.60): Honey-Oak Prep Counter + Live Animated Chef + Assembly Plate
            //    Row C (y = 0.008..0.340): Brushed Stainless-Steel Ingredient Prep Tray (3x2 big bins!)

            Transform stovePanel = workspace.Find("StovePanel");
            Transform fryerPanel = workspace.Find("FryerPanel");
            Transform drinkPanel = workspace.Find("DrinkPanel");
            Transform counterPanel = workspace.Find("CounterPanel");

            // --- GRILL STOVE ZONE (x = 0.015..0.475, y = 0.605..0.990) ---
            if (stovePanel != null)
            {
                stovePanel.gameObject.SetActive(true);
                SetAnchors(stovePanel, 0.015f, 0.605f, 0.475f, 0.990f);
                AddZoneGlow(stovePanel, rounded, StationType.Stove);
                AddEquipmentSprite(stovePanel, "V2_GrillMachine", grillSpr, new Vector2(0.5f, 0.56f), new Vector2(465f, 255f));
                AddZoneLabel(stovePanel, "V2_GrillLabel", "GRILL", new Vector2(0.5f, 0.945f));

                // Compact side-by-side Patty & Sausage sizzling directly on the cast-iron grates!
                StationController[] stoveStations = stovePanel.GetComponentsInChildren<StationController>(true);
                for (int i = 0; i < stoveStations.Length; i++)
                {
                    float cx = i == 0 ? 0.28f : 0.72f;
                    RestyleCompactStation(stoveStations[i], rounded, new Vector2(cx, 0.47f), new Vector2(212f, 225f), iconSize: new Vector2(126f, 90f));
                }
            }

            // --- DEEP FRYER ZONE (x = 0.483..0.735, y = 0.605..0.990) ---
            if (fryerPanel != null)
            {
                fryerPanel.gameObject.SetActive(true);
                SetAnchors(fryerPanel, 0.483f, 0.605f, 0.735f, 0.990f);
                AddZoneGlow(fryerPanel, rounded, StationType.Fryer);
                AddEquipmentSprite(fryerPanel, "V2_FryerMachine", fryerSpr, new Vector2(0.5f, 0.56f), new Vector2(252f, 240f));
                AddZoneLabel(fryerPanel, "V2_FryerLabel", "FRYER", new Vector2(0.5f, 0.945f));

                StationController[] fryerStations = fryerPanel.GetComponentsInChildren<StationController>(true);
                foreach (StationController sc in fryerStations)
                {
                    RestyleCompactStation(sc, rounded, new Vector2(0.5f, 0.48f), new Vector2(236f, 228f), iconSize: new Vector2(122f, 108f));
                }
            }

            // --- LEMONADE DISPENSER ZONE (x = 0.743..0.985, y = 0.605..0.990) ---
            if (drinkPanel != null)
            {
                drinkPanel.gameObject.SetActive(true);
                SetAnchors(drinkPanel, 0.743f, 0.605f, 0.985f, 0.990f);
                AddZoneGlow(drinkPanel, rounded, StationType.DrinkStation);
                AddEquipmentSprite(drinkPanel, "V2_DrinkMachine", drinkSpr, new Vector2(0.5f, 0.62f), new Vector2(180f, 240f));
                AddZoneLabel(drinkPanel, "V2_DrinkLabel", "DRINKS", new Vector2(0.5f, 0.945f));

                StationController[] drinkStations = drinkPanel.GetComponentsInChildren<StationController>(true);
                foreach (StationController sc in drinkStations)
                {
                    RestyleCompactStation(sc, rounded, new Vector2(0.5f, 0.44f), new Vector2(226f, 220f), iconSize: new Vector2(68f, 76f), iconAnchorY: 0.42f);
                }
            }

            // --- PREP COUNTER + ASSEMBLY PLATE + CHEF + STEEL INGREDIENT BINS ---
            if (counterPanel != null)
            {
                counterPanel.gameObject.SetActive(true);
                SetAnchors(counterPanel, 0f, 0f, 1f, 1f);
                // Render counter prep surface behind equipment controls cleanly
                counterPanel.transform.SetAsFirstSibling();
                backPlane.transform.SetAsFirstSibling();

                DestroyChild(counterPanel, "V2_PrepWoodSurface");
                GameObject woodSurf = CreateImg("V2_PrepWoodSurface", counterPanel, counterSpr, Color.white, false);
                RectTransform wsRt = woodSurf.GetComponent<RectTransform>();
                wsRt.anchorMin = new Vector2(0.01f, 0.345f);
                wsRt.anchorMax = new Vector2(0.99f, 0.602f);
                wsRt.offsetMin = Vector2.zero; wsRt.offsetMax = Vector2.zero;
                woodSurf.transform.SetAsFirstSibling();

                // Prep zone glow behind AssemblyPlate
                DestroyChild(counterPanel, "V2_PlateGlow");
                GameObject pGlow = CreateImg("V2_PlateGlow", counterPanel, rounded, new Color(1f, 0.86f, 0.28f, 0f), false);
                pGlow.GetComponent<RectTransform>().SetRect(new Vector2(0.52f, 0.480f), new Vector2(390f, 165f));
                pGlow.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                var pHl = pGlow.AddComponent<KitchenZoneHighlighter>();
                SerializedObject phSO = new SerializedObject(pHl);
                phSO.FindProperty("zoneType").enumValueIndex = (int)StationType.Counter;
                phSO.ApplyModifiedPropertiesWithoutUndo();

                // Live Animated Chef Avatar on left side of the butcher-block counter!
                Transform chef = counterPanel.Find("ChefKitchenAvatar");
                if (chef != null)
                {
                    chef.GetComponent<RectTransform>().SetRect(new Vector2(0.145f, 0.495f), new Vector2(165f, 165f));
                    chef.SetAsLastSibling();
                }

                // Porcelain AssemblyPlate centered right on top of the honey-oak counter!
                Transform plate = counterPanel.Find("AssemblyPlate");
                if (plate != null)
                {
                    plate.GetComponent<RectTransform>().SetRect(new Vector2(0.52f, 0.480f), new Vector2(350f, 138f));
                    plate.SetAsLastSibling();
                }

                // Brushed Stainless-Steel Ingredient Prep Tray at bottom (y = 0.008..0.338)
                Transform tray = counterPanel.Find("IngredientTray");
                if (tray != null)
                {
                    RectTransform tRt = tray.GetComponent<RectTransform>();
                    tRt.anchorMin = new Vector2(0.02f, 0.008f);
                    tRt.anchorMax = new Vector2(0.98f, 0.338f);
                    tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;

                    Image tImg = tray.GetComponent<Image>();
                    if (tImg != null)
                    {
                        if (rounded != null) { tImg.sprite = rounded; tImg.type = Image.Type.Sliced; }
                        tImg.color = SteelTrayBg;
                    }

                    GridLayoutGroup g = tray.GetComponent<GridLayoutGroup>();
                    if (g != null)
                    {
                        g.cellSize = new Vector2(314f, 108f);
                        g.spacing = new Vector2(16f, 12f);
                        g.padding = new RectOffset(24, 24, 12, 12);
                        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                        g.constraintCount = 3;
                    }

                    Outline ol = tray.GetComponent<Outline>() ?? tray.gameObject.AddComponent<Outline>();
                    ol.effectColor = SteelTrayBorder;
                    ol.effectDistance = new Vector2(3f, -3f);
                }
            }

            // Ensure bottom Clear Plate & SERVE! sit neatly below the steel tray
            SetBannerRect(safeRoot.Find("ClearPlateButton"), 0.048f, 340f, 88f, anchorX: 0.24f);
            SetBannerRect(safeRoot.Find("ServeButton"), 0.048f, 490f, 92f, anchorX: 0.68f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Version 2.0 Step 2 COMPLETE! Welcome to your Unified Real Kitchen — Grill, Deep Fryer, Lemonade Dispenser & Butcher-Block Plate all live together!");
        }

        private static void RestyleCompactStation(StationController sc, Sprite rounded, Vector2 anchor, Vector2 size, Vector2 iconSize, float iconAnchorY = 0.57f)
        {
            if (sc == null) return;
            RectTransform rt = sc.GetComponent<RectTransform>();
            rt.SetRect(anchor, size);

            // Make card background transparent so the REAL illustrated machine shines right through!
            Image cardImg = sc.GetComponent<Image>();
            if (cardImg != null) cardImg.color = new Color(1f, 1f, 1f, 0f);

            // Hide clunky tall card title so our sleek mini badge label shines instead
            Transform title = sc.transform.Find("Title");
            if (title != null) title.gameObject.SetActive(false);

            Transform status = sc.transform.Find("StatusText");
            if (status != null) status.gameObject.SetActive(false);

            // Position sizzling/frying/pouring item right ON the machine!
            Transform icon = sc.transform.Find("ItemIcon");
            if (icon != null)
            {
                icon.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, iconAnchorY), iconSize);
            }

            // Compact Drink pour visuals aligned cleanly under the chrome spigot tap!
            Transform liquid = sc.transform.Find("DrinkLiquidFill");
            if (liquid != null) liquid.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.39f), new Vector2(36f, 48f));
            Transform stream = sc.transform.Find("PourStream");
            if (stream != null) stream.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.54f), new Vector2(14f, 46f));
            Transform line = sc.transform.Find("CupFillLine");
            if (line != null) line.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.44f), new Vector2(46f, 4f));

            // Crisp floating FLIP!/READY! cue badge
            Transform cue = sc.transform.Find("CueBadge");
            if (cue != null)
            {
                cue.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.86f), new Vector2(128f, 38f));
                Text ct = cue.GetComponentInChildren<Text>();
                if (ct != null) ct.fontSize = 19;
            }

            // Sleek horizontal progress bar directly across the machine's front panel
            Transform pBg = sc.transform.Find("ProgressBg");
            if (pBg != null)
            {
                pBg.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.255f), new Vector2(size.x - 24f, 18f));
                Image bi = pBg.GetComponent<Image>();
                if (bi != null)
                {
                    bi.preserveAspect = false;
                    if (rounded != null) { bi.sprite = rounded; bi.type = Image.Type.Sliced; }
                    bi.color = new Color(0.22f, 0.16f, 0.10f, 0.78f);
                }
                Transform fill = pBg.Find("ProgressFill");
                if (fill != null)
                {
                    Image fi = fill.GetComponent<Image>();
                    if (fi != null) fi.preserveAspect = false;
                }
                Transform marker = pBg.Find("FillLineMarker");
                if (marker != null)
                {
                    marker.GetComponent<RectTransform>().sizeDelta = new Vector2(6f, 26f);
                }
            }

            // Big kid-friendly action button right at the bottom edge of the machine
            Transform btn = sc.transform.Find("ActionButton");
            if (btn != null)
            {
                btn.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.09f), new Vector2(size.x - 16f, 48f));
                Text bt = btn.GetComponentInChildren<Text>();
                if (bt != null)
                {
                    bt.fontSize = 17;
                    bt.resizeTextForBestFit = true;
                    bt.resizeTextMinSize = 13;
                    bt.resizeTextMaxSize = 19;
                }
            }
        }

        private static void AddZoneGlow(Transform panel, Sprite rounded, StationType type)
        {
            DestroyChild(panel, "V2_ZoneGlow");
            GameObject glow = CreateImg("V2_ZoneGlow", panel, rounded, new Color(1f, 0.86f, 0.28f, 0f), false);
            RectTransform rt = glow.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            glow.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
            glow.transform.SetAsFirstSibling();

            KitchenZoneHighlighter hl = glow.AddComponent<KitchenZoneHighlighter>();
            SerializedObject so = new SerializedObject(hl);
            so.FindProperty("zoneType").enumValueIndex = (int)type;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddEquipmentSprite(Transform panel, string name, Sprite spr, Vector2 anchor, Vector2 size)
        {
            DestroyChild(panel, name);
            if (spr == null) return;
            GameObject go = CreateImg(name, panel, spr, Color.white, true);
            go.GetComponent<RectTransform>().SetRect(anchor, size);
            // Keep right above zone glow (index 1) and behind food items/buttons!
            go.transform.SetSiblingIndex(1);
        }

        private static void AddZoneLabel(Transform panel, string name, string label, Vector2 anchor)
        {
            DestroyChild(panel, name);
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");
            GameObject pill = CreateImg(name, panel, rounded, new Color(0.24f, 0.14f, 0.08f, 0.86f), false);
            pill.GetComponent<RectTransform>().SetRect(anchor, new Vector2(118f, 28f));
            pill.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;

            GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            txtGo.transform.SetParent(pill.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            Text t = txtGo.GetComponent<Text>();
            t.font = f; t.text = label; t.fontSize = 15; t.fontStyle = FontStyle.Bold;
            t.color = new Color(1f, 0.94f, 0.72f, 1f);
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        }

        private static Sprite ImportKitchenSprite(string assetPath, int maxSize)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.maxTextureSize = maxSize;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static GameObject CreateImg(string name, Transform parent, Sprite spr, Color col, bool preserveAspect)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image im = go.GetComponent<Image>();
            im.sprite = spr;
            im.color = col;
            im.preserveAspect = preserveAspect;
            im.raycastTarget = false;
            return go;
        }

        private static void DestroyChild(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        private static void SetAnchors(Transform t, float xMin, float yMin, float xMax, float yMax)
        {
            RectTransform rt = t.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetBannerRect(Transform t, float anchorY, float width, float height, float anchorX = 0.5f)
        {
            if (t == null) return;
            t.GetComponent<RectTransform>().SetRect(new Vector2(anchorX, anchorY), new Vector2(width, height));
        }

        private static void SetRect(this RectTransform rt, Vector2 anchor, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }
    }
}
