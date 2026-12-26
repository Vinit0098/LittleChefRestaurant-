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
    /// Version 2.0 Step 2B: Cozy 4-in-a-Row Cafe Kitchen Layout!
    /// All 4 REAL machines sit equally side-by-side on one shelf (Patty Grill | Sausage Grill | Deep Fryer | Lemonade Dispenser),
    /// framed by our original tomato basket, checkered placemat, cutting board + shakers, brass service bell,
    /// cloche icons on Clear/Serve buttons, twinkling hint sparkles, and pulsing SERVE! glow.
    /// 100% compliant with all 5 Overrides: NO energy bar, NO gems, NO + store buttons, 100% offline!
    /// </summary>
    public static class LittleChefV2CozyKitchenBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color GoldTrim = new Color(0.98f, 0.78f, 0.22f, 1f);
        private static readonly Color CreamGold = new Color(1f, 0.96f, 0.82f, 0.98f);
        private static readonly Color SteelShelf = new Color(0.94f, 0.89f, 0.81f, 0.94f);
        private static readonly Color SteelTray = new Color(0.84f, 0.82f, 0.79f, 0.96f);

        [MenuItem("Little Chef/Version 2.0/Step 2B: Apply Cozy 4-Station Cafe Layout", false, 111)]
        public static void BuildCozyCafeLayout()
        {
            // Import all crisp original kitchen & prop sprites
            Sprite backdropSpr = ImportSpr("Assets/Art/Kitchen/kitchen_cafe_backdrop.png", 2048);
            Sprite grillSpr = ImportSpr("Assets/Art/Kitchen/kitchen_grill_stove.png", 1024);
            Sprite fryerSpr = ImportSpr("Assets/Art/Kitchen/kitchen_deep_fryer.png", 1024);
            Sprite drinkSpr = ImportSpr("Assets/Art/Kitchen/kitchen_drink_dispenser.png", 1024);
            Sprite counterSpr = ImportSpr("Assets/Art/Kitchen/kitchen_prep_counter.png", 1024);

            Sprite tomatoBasketSpr = ImportSpr("Assets/Art/Kitchen/prop_tomato_basket.png", 512);
            Sprite cuttingBoardSpr = ImportSpr("Assets/Art/Kitchen/prop_cutting_board.png", 512);
            Sprite placematSpr = ImportSpr("Assets/Art/Kitchen/prop_placemat.png", 640);
            Sprite bellSpr = ImportSpr("Assets/Art/Kitchen/prop_service_bell.png", 256);
            Sprite clocheSpr = ImportSpr("Assets/Art/Kitchen/prop_cloche_icon.png", 256);

            Sprite sparkleSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_sparkle.png");
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null) return;
            Transform safeRoot = canvasTr.Find("SafeAreaRoot") ?? canvasTr;

            // 1. Cozy Sunlit Cafe Backdrop (full-bleed)
            Transform bgWall = canvasTr.Find("BackgroundWall");
            if (bgWall != null && backdropSpr != null)
            {
                Image bgImg = bgWall.GetComponent<Image>();
                bgImg.sprite = backdropSpr;
                bgImg.color = Color.white;
                bgImg.preserveAspect = false;
                bgImg.type = Image.Type.Simple;
            }

            // 2. Honey-Oak Dining Counter Beam + Brass Service Bell + Gold-Bordered "Little Chef" Plaque
            Transform counterBeam = safeRoot.Find("KitchenCounter");
            if (counterBeam != null && counterSpr != null)
            {
                Image ci = counterBeam.GetComponent<Image>();
                ci.sprite = counterSpr; ci.color = Color.white; ci.preserveAspect = false;
                RectTransform crt = counterBeam.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0f, 0.625f); crt.anchorMax = new Vector2(1f, 0.625f);
                crt.sizeDelta = new Vector2(0f, 96f); crt.anchoredPosition = Vector2.zero;
            }

            Transform sign = safeRoot.Find("RestaurantSign");
            if (sign != null)
            {
                sign.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.622f), new Vector2(360f, 52f));
                Image si = sign.GetComponent<Image>();
                if (si != null && rounded != null) { si.sprite = rounded; si.type = Image.Type.Sliced; si.color = CreamGold; }
                Outline so = sign.GetComponent<Outline>() ?? sign.gameObject.AddComponent<Outline>();
                so.effectColor = GoldTrim; so.effectDistance = new Vector2(3f, -3f);
                sign.SetAsLastSibling();
            }

            // Cute tappable Brass Service Bell on the left side of the dining counter!
            DestroyChild(safeRoot, "V2_ServiceBell");
            if (bellSpr != null)
            {
                GameObject bellGo = MakeImg("V2_ServiceBell", safeRoot, bellSpr, Color.white, true, raycast: true);
                bellGo.GetComponent<RectTransform>().SetRect(new Vector2(0.18f, 0.656f), new Vector2(78f, 78f));
                Button bellBtn = bellGo.AddComponent<Button>();
                bellBtn.targetGraphic = bellGo.GetComponent<Image>();
                bellGo.AddComponent<ServiceBellAnimator>();
            }

            // Hide old station tab bar completely (all 4 machines are live together!)
            Transform tabBar = safeRoot.Find("StationTabBar");
            if (tabBar != null) tabBar.gameObject.SetActive(false);

            // 3. Cozy Hint Banner with Twinkling Golden Sparkles
            Transform orderSteps = safeRoot.Find("OrderStepsCard");
            if (orderSteps != null) orderSteps.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.562f), new Vector2(960f, 76f));

            Transform hintBanner = safeRoot.Find("HintBanner");
            if (hintBanner != null)
            {
                hintBanner.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.508f), new Vector2(880f, 54f));
                Image hi = hintBanner.GetComponent<Image>();
                if (hi != null && rounded != null) { hi.sprite = rounded; hi.type = Image.Type.Sliced; hi.color = CreamGold; }
                Outline ho = hintBanner.GetComponent<Outline>() ?? hintBanner.gameObject.AddComponent<Outline>();
                ho.effectColor = new Color(0.95f, 0.78f, 0.34f, 0.75f); ho.effectDistance = new Vector2(2f, -2f);

                DestroyChild(hintBanner, "SparkleL"); DestroyChild(hintBanner, "SparkleR");
                if (sparkleSpr != null)
                {
                    var sL = MakeImg("SparkleL", hintBanner, sparkleSpr, Color.white, true, false);
                    sL.GetComponent<RectTransform>().SetRect(new Vector2(0.055f, 0.5f), new Vector2(30f, 30f));
                    sL.AddComponent<HintSparkleAnimator>();

                    var sR = MakeImg("SparkleR", hintBanner, sparkleSpr, Color.white, true, false);
                    sR.GetComponent<RectTransform>().SetRect(new Vector2(0.945f, 0.5f), new Vector2(30f, 30f));
                    var aR = sR.AddComponent<HintSparkleAnimator>();
                    SerializedObject aSO = new SerializedObject(aR);
                    aSO.FindProperty("phaseOffset").floatValue = 1.6f;
                    aSO.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // 4. Unified 4-in-a-Row StationWorkspace (x = 0..1, y = 0.098..0.480)
            Transform workspace = safeRoot.Find("StationWorkspace");
            if (workspace == null) return;
            SetAnchors(workspace, 0f, 0.098f, 1f, 0.480f);

            // Enable unifiedMode
            KitchenController kc = Object.FindAnyObjectByType<KitchenController>(FindObjectsInactive.Include);
            if (kc != null)
            {
                SerializedObject kcSO = new SerializedObject(kc);
                kcSO.FindProperty("unifiedMode").boolValue = true;
                kcSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(kc);
            }

            // Clean prior v2 props for safe re-runs
            DestroyChild(workspace, "V2_KitchenFloorBacking");
            DestroyChild(workspace, "V2_MachineShelfBar");
            DestroyChild(workspace, "V2_CozyRow4");

            // Sleek marble countertop ledge right under the 4 machines (lets pretty subway tiles show behind!)
            GameObject shelfBack = MakeImg("V2_MachineShelfBar", workspace, rounded, SteelShelf, false, false);
            SetAnchors(shelfBack.transform, 0.012f, 0.600f, 0.988f, 0.745f);
            shelfBack.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
            Outline shOl = shelfBack.AddComponent<Outline>();
            shOl.effectColor = new Color(0.68f, 0.56f, 0.42f, 0.65f); shOl.effectDistance = new Vector2(0f, -4f);
            shelfBack.transform.SetAsFirstSibling();

            // Gather all 4 StationControllers (Patty, Sausage, Fries, Lemonade)
            StationController[] allStations = workspace.GetComponentsInChildren<StationController>(true);
            StationController pattySC = null, sausageSC = null, fryerSC = null, drinkSC = null;
            foreach (StationController sc in allStations)
            {
                string id = sc.ReadyIngredientId;
                if (id == "patty_cooked") pattySC = sc;
                else if (id == "sausage_cooked") sausageSC = sc;
                else if (id == "fries_golden") fryerSC = sc;
                else if (id == "lemonade_poured") drinkSC = sc;
            }

            // Make Stove/Fryer/Drink panels full-width transparent containers so all 4 stations sit side-by-side cleanly!
            Transform stovePanel = workspace.Find("StovePanel");
            Transform fryerPanel = workspace.Find("FryerPanel");
            Transform drinkPanel = workspace.Find("DrinkPanel");
            Transform counterPanel = workspace.Find("CounterPanel");

            foreach (Transform p in new[] { stovePanel, fryerPanel, drinkPanel })
            {
                if (p == null) continue;
                p.gameObject.SetActive(true);
                SetAnchors(p, 0f, 0.600f, 1f, 0.992f);
                DestroyChild(p, "V2_ZoneGlow");
                DestroyChild(p, "V2_GrillMachine"); DestroyChild(p, "V2_GrillLabel");
                DestroyChild(p, "V2_FryerMachine"); DestroyChild(p, "V2_FryerLabel");
                DestroyChild(p, "V2_DrinkMachine"); DestroyChild(p, "V2_DrinkLabel");
            }

            // Force-reimport upgraded hand-painted buns + 3D shaded patties & sausages!
            ImportSpr("Assets/Art/Ingredients/bun_top.png", 256);
            ImportSpr("Assets/Art/Ingredients/bun_bottom.png", 256);
            Sprite pattyRawSpr = ImportSpr("Assets/Art/Ingredients/patty_raw.png", 256);
            Sprite pattyCookedSpr = ImportSpr("Assets/Art/Ingredients/patty_cooked.png", 256);
            Sprite sausageRawSpr = ImportSpr("Assets/Art/Ingredients/sausage_raw.png", 256);
            Sprite sausageCookedSpr = ImportSpr("Assets/Art/Ingredients/sausage_cooked.png", 256);

            // Sync updated raw/ready icons onto station controllers immediately (keep fries loose golden inside the fryer basket, NOT the red cardboard box!)
            Sprite potatoRawSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/potato_raw.png");
            Sprite friesGoldenSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fries_golden.png");
            UpdateStationSprites(pattySC, pattyRawSpr, pattyCookedSpr);
            UpdateStationSprites(sausageSC, sausageRawSpr, sausageCookedSpr);
            UpdateStationSprites(fryerSC, potatoRawSpr, friesGoldenSpr);

            // Place the 4 equal side-by-side real kitchen machines with food squarely INSIDE grates/basket/tap!
            LayoutMachineSlot(pattySC, grillSpr, rounded, 0.135f, new Vector2(246f, 250f), new Vector2(236f, 178f), new Vector2(96f, 56f), 0.745f, 0.62f, StationType.Stove, "COOK PATTY");
            LayoutMachineSlot(sausageSC, grillSpr, rounded, 0.378f, new Vector2(246f, 250f), new Vector2(236f, 178f), new Vector2(96f, 58f), 0.750f, 0.62f, StationType.Stove, "COOK SAUSAGE");
            LayoutMachineSlot(fryerSC, fryerSpr, rounded, 0.622f, new Vector2(246f, 250f), new Vector2(226f, 196f), new Vector2(84f, 62f), 0.715f, 0.60f, StationType.Fryer, "FRY FRIES", iconAnchorX: 0.54f);
            LayoutMachineSlot(drinkSC, drinkSpr, rounded, 0.865f, new Vector2(246f, 250f), new Vector2(160f, 206f), new Vector2(58f, 66f), 0.43f, 0.64f, StationType.DrinkStation, "FILL LEMONADE");

            // 5. Front Honey-Oak Prep Workbench + Checkered Placemat + Tomato Basket + Cutting Board Props + Live Chef!
            if (counterPanel != null)
            {
                counterPanel.gameObject.SetActive(true);
                SetAnchors(counterPanel, 0f, 0f, 1f, 1f);
                counterPanel.transform.SetAsFirstSibling();
                shelfBack.transform.SetAsFirstSibling();

                DestroyChild(counterPanel, "V2_PrepWoodSurface");
                GameObject woodSurf = MakeImg("V2_PrepWoodSurface", counterPanel, counterSpr, Color.white, false, false);
                SetAnchors(woodSurf.transform, 0.01f, 0.338f, 0.99f, 0.598f);
                woodSurf.transform.SetAsFirstSibling();

                // Red-and-Cream Checkered Placemat directly beneath the porcelain plate!
                DestroyChild(counterPanel, "V2_Placemat");
                if (placematSpr != null)
                {
                    GameObject matGo = MakeImg("V2_Placemat", counterPanel, placematSpr, Color.white, true, false);
                    matGo.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.468f), new Vector2(360f, 150f));
                    matGo.transform.SetSiblingIndex(1);
                }

                // Cozy Wicker Tomato Basket (left of placemat)
                DestroyChild(counterPanel, "V2_TomatoBasket");
                if (tomatoBasketSpr != null)
                {
                    GameObject tb = MakeImg("V2_TomatoBasket", counterPanel, tomatoBasketSpr, Color.white, true, false);
                    tb.GetComponent<RectTransform>().SetRect(new Vector2(0.245f, 0.505f), new Vector2(126f, 126f));
                }

                // Cozy Cutting Board w/ Lettuce, Cheese & Salt/Pepper Shakers (right of placemat)
                DestroyChild(counterPanel, "V2_CuttingBoardProps");
                if (cuttingBoardSpr != null)
                {
                    GameObject cb = MakeImg("V2_CuttingBoardProps", counterPanel, cuttingBoardSpr, Color.white, true, false);
                    cb.GetComponent<RectTransform>().SetRect(new Vector2(0.805f, 0.505f), new Vector2(168f, 128f));
                }

                // Live Animated Chef Avatar peeking cheerfully beside the workbench (far left)!
                Transform chef = counterPanel.Find("ChefKitchenAvatar");
                if (chef != null)
                {
                    chef.GetComponent<RectTransform>().SetRect(new Vector2(0.095f, 0.500f), new Vector2(150f, 150f));
                    chef.SetAsLastSibling();
                }

                // Prep Zone Glow cleanly tucked behind AssemblyPlate (no yellow overhang!)
                DestroyChild(counterPanel, "V2_PlateGlow");
                GameObject pGlow = MakeImg("V2_PlateGlow", counterPanel, rounded, new Color(1f, 0.86f, 0.28f, 0f), false, false);
                pGlow.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.482f), new Vector2(318f, 118f));
                pGlow.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                var pHl = pGlow.AddComponent<KitchenZoneHighlighter>();
                SerializedObject phSO = new SerializedObject(pHl);
                phSO.FindProperty("zoneType").enumValueIndex = (int)StationType.Counter;
                phSO.ApplyModifiedPropertiesWithoutUndo();

                // Porcelain AssemblyPlate centered right on top of the checkered placemat!
                Transform plate = counterPanel.Find("AssemblyPlate");
                if (plate != null)
                {
                    plate.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.482f), new Vector2(300f, 118f));
                    plate.SetAsLastSibling();
                }

                // Warm Stainless-Cream Ingredient Tray (3x2 crisp wide bins — ALWAYS on top of wood!)
                Transform tray = counterPanel.Find("IngredientTray");
                if (tray != null)
                {
                    SetAnchors(tray, 0.025f, 0.008f, 0.975f, 0.332f);
                    tray.SetAsLastSibling();
                    Image ti = tray.GetComponent<Image>();
                    if (ti != null) { if (rounded != null) { ti.sprite = rounded; ti.type = Image.Type.Sliced; } ti.color = SteelTray; }
                    GridLayoutGroup g = tray.GetComponent<GridLayoutGroup>();
                    if (g != null)
                    {
                        g.cellSize = new Vector2(314f, 106f);
                        g.spacing = new Vector2(14f, 12f);
                        g.padding = new RectOffset(22, 22, 12, 12);
                    }
                    Outline tol = tray.GetComponent<Outline>() ?? tray.gameObject.AddComponent<Outline>();
                    tol.effectColor = new Color(0.54f, 0.46f, 0.38f, 0.85f);
                    tol.effectDistance = new Vector2(3f, -3f);
                }
            }

            // 6. Glossy Bottom Buttons (Clear Plate & SERVE!) with cute serving dome cloche icons + Ready Pulse!
            CookingManager cookMgr = Object.FindAnyObjectByType<CookingManager>(FindObjectsInactive.Include);
            Transform clearBtn = safeRoot.Find("ClearPlateButton");
            if (clearBtn != null)
            {
                clearBtn.GetComponent<RectTransform>().SetRect(new Vector2(0.24f, 0.048f), new Vector2(356f, 88f));
                AddButtonClocheIcon(clearBtn, clocheSpr, new Vector2(0.16f, 0.5f), 54f);
            }

            Transform serveBtn = safeRoot.Find("ServeButton");
            if (serveBtn != null)
            {
                serveBtn.GetComponent<RectTransform>().SetRect(new Vector2(0.68f, 0.048f), new Vector2(490f, 92f));
                AddButtonClocheIcon(serveBtn, clocheSpr, new Vector2(0.18f, 0.5f), 62f);
                ServeButtonPulse pulse = serveBtn.GetComponent<ServeButtonPulse>() ?? serveBtn.gameObject.AddComponent<ServeButtonPulse>();
                SerializedObject pSO = new SerializedObject(pulse);
                pSO.FindProperty("cookingManager").objectReferenceValue = cookMgr;
                pSO.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Version 2.0 Step 2B COMPLETE! Cozy 4-Station Real Cafe Kitchen is live!");
        }

        private static void UpdateStationSprites(StationController sc, Sprite rawSpr, Sprite readySpr)
        {
            if (sc == null) return;
            SerializedObject so = new SerializedObject(sc);
            if (rawSpr != null) so.FindProperty("rawSprite").objectReferenceValue = rawSpr;
            if (readySpr != null) so.FindProperty("readySprite").objectReferenceValue = readySpr;
            so.ApplyModifiedPropertiesWithoutUndo();
            Transform ic = sc.transform.Find("ItemIcon");
            if (ic != null && rawSpr != null)
            {
                Image im = ic.GetComponent<Image>();
                if (im != null) { im.sprite = rawSpr; im.preserveAspect = true; }
            }
        }

        private static void LayoutMachineSlot(StationController sc, Sprite machineSpr, Sprite rounded, float anchorX, Vector2 slotSize, Vector2 machineSize, Vector2 iconSize, float iconAnchorY, float machineAnchorY, StationType zoneType, string idleBtnLabel, float iconAnchorX = 0.5f)
        {
            if (sc == null) return;
            RectTransform rt = sc.GetComponent<RectTransform>();
            rt.SetRect(new Vector2(anchorX, 0.49f), slotSize);

            // Transparent card container so the real illustrated machine shines cleanly!
            Image cardImg = sc.GetComponent<Image>();
            if (cardImg != null) cardImg.color = new Color(1f, 1f, 1f, 0f);

            // Hide tall boxy labels from v1
            Transform title = sc.transform.Find("Title"); if (title != null) title.gameObject.SetActive(false);
            Transform status = sc.transform.Find("StatusText"); if (status != null) status.gameObject.SetActive(false);

            // Golden zone highlight behind machine
            DestroyChild(sc.transform, "V2_SlotGlow");
            GameObject glow = MakeImg("V2_SlotGlow", sc.transform, rounded, new Color(1f, 0.86f, 0.28f, 0f), false, false);
            glow.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, machineAnchorY), new Vector2(slotSize.x - 6f, machineSize.y + 18f));
            glow.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
            glow.transform.SetAsFirstSibling();
            var hl = glow.AddComponent<KitchenZoneHighlighter>();
            SerializedObject hSO = new SerializedObject(hl);
            hSO.FindProperty("zoneType").enumValueIndex = (int)zoneType;
            hSO.ApplyModifiedPropertiesWithoutUndo();

            // Real illustrated machine sprite
            DestroyChild(sc.transform, "V2_MachineGraphic");
            if (machineSpr != null)
            {
                GameObject mGo = MakeImg("V2_MachineGraphic", sc.transform, machineSpr, Color.white, true, false);
                mGo.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, machineAnchorY), machineSize);
                mGo.transform.SetSiblingIndex(1);
            }

            // Food sizzling/frying/pouring right on the machine!
            Transform icon = sc.transform.Find("ItemIcon");
            if (icon != null)
            {
                icon.GetComponent<RectTransform>().SetRect(new Vector2(iconAnchorX, iconAnchorY), iconSize);
                icon.SetSiblingIndex(2);
            }

            // Drink pour stream/liquid aligned cleanly under dispenser spigot
            Transform liquid = sc.transform.Find("DrinkLiquidFill");
            if (liquid != null) liquid.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.41f), new Vector2(34f, 44f));
            Transform stream = sc.transform.Find("PourStream");
            if (stream != null) stream.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.56f), new Vector2(14f, 42f));
            Transform line = sc.transform.Find("CupFillLine");
            if (line != null) line.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.46f), new Vector2(44f, 4f));

            // Cue badge (FLIP! / FILL LINE! / READY!)
            Transform cue = sc.transform.Find("CueBadge");
            if (cue != null)
            {
                cue.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.90f), new Vector2(124f, 34f));
                Text ct = cue.GetComponentInChildren<Text>();
                if (ct != null) ct.fontSize = 18;
            }

            // Sleek golden progress track directly above the pill button
            Transform pBg = sc.transform.Find("ProgressBg");
            if (pBg != null)
            {
                pBg.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.235f), new Vector2(slotSize.x - 24f, 16f));
                Image bi = pBg.GetComponent<Image>();
                if (bi != null)
                {
                    bi.preserveAspect = false;
                    if (rounded != null) { bi.sprite = rounded; bi.type = Image.Type.Sliced; }
                    bi.color = new Color(0.24f, 0.16f, 0.10f, 0.78f);
                }
                Transform fill = pBg.Find("ProgressFill");
                if (fill != null) fill.GetComponent<Image>().preserveAspect = false;
                Transform marker = pBg.Find("FillLineMarker");
                if (marker != null) marker.GetComponent<RectTransform>().sizeDelta = new Vector2(5f, 24f);
            }

            // Glossy rounded pill action button right at the bottom edge of the shelf!
            Transform btn = sc.transform.Find("ActionButton");
            if (btn != null)
            {
                btn.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.085f), new Vector2(slotSize.x - 14f, 48f));
                Outline bol = btn.GetComponent<Outline>() ?? btn.gameObject.AddComponent<Outline>();
                bol.effectColor = new Color(0.28f, 0.14f, 0.04f, 0.65f);
                bol.effectDistance = new Vector2(0f, -3f);
                Text bt = btn.GetComponentInChildren<Text>();
                if (bt != null)
                {
                    bt.text = idleBtnLabel;
                    bt.fontSize = 17;
                    bt.resizeTextForBestFit = true;
                    bt.resizeTextMinSize = 12;
                    bt.resizeTextMaxSize = 18;
                }
            }
        }

        private static void AddButtonClocheIcon(Transform btn, Sprite spr, Vector2 anchor, float size)
        {
            DestroyChild(btn, "ClocheIcon");
            if (spr == null) return;
            GameObject ic = MakeImg("ClocheIcon", btn, spr, Color.white, true, false);
            ic.GetComponent<RectTransform>().SetRect(anchor, new Vector2(size, size));
            Text lbl = btn.GetComponentInChildren<Text>();
            if (lbl != null)
            {
                RectTransform lrt = lbl.rectTransform;
                lrt.offsetMin = new Vector2(size * 0.85f, 0f);
            }
        }

        private static Sprite ImportSpr(string assetPath, int maxSize)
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

        private static GameObject MakeImg(string name, Transform parent, Sprite spr, Color col, bool preserveAspect, bool raycast)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image im = go.GetComponent<Image>();
            im.sprite = spr; im.color = col; im.preserveAspect = preserveAspect; im.raycastTarget = raycast;
            return go;
        }

        private static void DestroyChild(Transform p, string n) { Transform t = p.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        private static void SetAnchors(Transform t, float xmin, float ymin, float xmax, float ymax) { RectTransform rt = t.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(xmin, ymin); rt.anchorMax = new Vector2(xmax, ymax); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
        private static void SetRect(this RectTransform rt, Vector2 anchor, Vector2 size) { rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = size; }
    }
}
