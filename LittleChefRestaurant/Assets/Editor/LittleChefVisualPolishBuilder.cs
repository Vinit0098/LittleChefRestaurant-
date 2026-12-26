using System.IO;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Visual, Animation & Layout Polish Builder:
    /// 1. Upgrades French Fries (in-place overflowing red-and-gold Fry Box!), Bread, Cheese, Hot Dog Bun, Mustard.
    /// 2. Fixes squished station ProgressBg bars across all 4 cooking stations.
    /// 3. Fixes RestaurantSign & DEV button overlaps seen on real Android phones.
    /// 4. Upgrades station tab CueDots to crisp round notification dots.
    /// 5. Wires KitchenChefAnimator (idle breathing + joyful hop!) & StationFXAnimator (bubbles, steam, sparkles!).
    /// </summary>
    public static class LittleChefVisualPolishBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private static readonly Color32 OutlineCol = new Color32(72, 46, 30, 255);

        [MenuItem("Little Chef/Polish: Upgrade Art, Animations & Layout Fix", false, 89)]
        public static void RunVisualPolish()
        {
            GenerateUpgradedSprites();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            UpdateFriesAssets();
            PolishRestaurantScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Visual Polish complete! Upgraded Fries & food art, fixed station progress bars, fixed overlaps, and added live animations!");
        }

        private static void GenerateUpgradedSprites()
        {
            SaveSprite("Assets/Art/Ingredients/potato_raw.png", CreatePotatoSticksTex(256, 200, cooked: false));
            SaveSprite("Assets/Art/Ingredients/fries_golden.png", CreatePotatoSticksTex(256, 200, cooked: true));
            SaveSprite("Assets/Art/Ingredients/fry_box.png", CreateFryBoxTex(256, 220, withFries: false));
            SaveSprite("Assets/Art/Ingredients/fries_boxed_plate.png", CreateFryBoxTex(256, 240, withFries: true));
            SaveSprite("Assets/Art/Ingredients/bread_bottom.png", CreateBreadSliceTex(256, 130, isTop: false));
            SaveSprite("Assets/Art/Ingredients/bread_top.png", CreateBreadSliceTex(256, 130, isTop: true));
            SaveSprite("Assets/Art/Ingredients/cheese.png", CreateCheeseSliceTex(256, 120));
            SaveSprite("Assets/Art/Ingredients/hotdog_bun.png", CreateHotDogBunTex(256, 140));
            SaveSprite("Assets/Art/Ingredients/mustard_sauce.png", CreateMustardTex(256, 110));
            SaveSprite("Assets/Art/UI/fx_oil_bubble.png", CreateOilBubbleTex(64, 64));
        }

        private static Texture2D Blank(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            return t;
        }

        private static Texture2D CreatePotatoSticksTex(int w, int h, bool cooked)
        {
            Texture2D t = Blank(w, h);
            Color baseCol = cooked ? new Color(0.99f, 0.78f, 0.16f, 1f) : new Color(0.96f, 0.89f, 0.66f, 1f);
            Color shadeCol = cooked ? new Color(0.88f, 0.56f, 0.08f, 1f) : new Color(0.82f, 0.72f, 0.46f, 1f);
            Color hiCol = cooked ? new Color(1f, 0.94f, 0.48f, 1f) : new Color(1f, 0.96f, 0.84f, 1f);

            // Cute fanned bouquet of 7 rounded fries / potato sticks!
            float[] xs = { 70, 96, 124, 152, 180, 110, 144 };
            float[] ys = { 92, 102, 106, 100, 90, 84, 82 };
            float[] angs = { -0.34f, -0.18f, -0.02f, 0.16f, 0.34f, -0.09f, 0.09f };
            float[] lens = { 62, 70, 74, 68, 62, 60, 62 };

            for (int i = 0; i < xs.Length; i++)
            {
                DrawCapsuleFry(t, xs[i], ys[i], 14f, lens[i], angs[i], baseCol, shadeCol, hiCol);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateFryBoxTex(int w, int h, bool withFries)
        {
            Texture2D t = Blank(w, h);
            Color redMain = new Color(0.90f, 0.18f, 0.18f, 1f);
            Color redShade = new Color(0.70f, 0.10f, 0.12f, 1f);
            Color redShine = new Color(0.98f, 0.42f, 0.36f, 1f);
            Color gold = new Color(1f, 0.82f, 0.18f, 1f);
            Color goldDark = new Color(0.86f, 0.56f, 0.08f, 1f);
            Color fryHi = new Color(1f, 0.94f, 0.52f, 1f);

            // 1. If full plate/finished sprite, draw overflowing golden fries bursting behind the front lip!
            if (withFries)
            {
                float[] xs = { 78, 96, 114, 130, 148, 166, 182, 106, 152 };
                float[] ys = { 142, 156, 166, 174, 168, 154, 142, 150, 152 };
                float[] angs = { -0.34f, -0.22f, -0.10f, 0.02f, 0.12f, 0.24f, 0.36f, -0.15f, 0.17f };
                float[] lens = { 56, 66, 72, 76, 72, 64, 54, 62, 64 };
                for (int i = 0; i < xs.Length; i++)
                {
                    DrawCapsuleFry(t, xs[i], ys[i], 13f, lens[i], angs[i], gold, goldDark, fryHi);
                }
            }

            // 2. Classic tapered red fast-food fry box with curved scalloped front dip!
            int topY = withFries ? 128 : 158;
            int botY = 26;
            for (int y = botY - 7; y <= topY + 7; y++)
            {
                for (int x = 50; x <= 206; x++)
                {
                    if (y < botY - 7 || y > topY + 7) continue;
                    float v = Mathf.Clamp01((y - botY) / (float)(topY - botY));
                    float halfW = Mathf.Lerp(50f, 68f, v);
                    float dx = Mathf.Abs(x - 128f);
                    // Curved dip in top rim of box!
                    float rimY = topY - Mathf.Sin(Mathf.Clamp01(1f - dx / 68f) * Mathf.PI * 0.5f) * (withFries ? 26f : 22f);

                    bool insideOuter = dx <= halfW + 7f && y >= botY - 7f && y <= rimY + 7f;
                    if (!insideOuter) continue;

                    bool insideInner = dx <= halfW && y >= botY && y <= rimY;
                    if (!insideInner)
                    {
                        t.SetPixel(x, y, OutlineCol);
                    }
                    else
                    {
                        // Left highlight stripe + right shadow curve for glossy 3D carton feel!
                        float side = (x - 128f) / halfW;
                        Color c = side > 0.52f ? redShade : (side < -0.45f ? redShine : redMain);
                        // Crisp golden rim highlight along the bottom
                        if (y < botY + 11) c = gold;
                        t.SetPixel(x, y, c);
                    }
                }
            }

            // Cute golden smile arch / emblem on front of the red fry box
            int emblemY = withFries ? 66 : 82;
            FillOutlineEllipse(t, 128, emblemY, 24, 20, 4f, gold);
            FillEllipse(t, 128, emblemY + 3, 16, 12, fryHi);
            FillEllipse(t, 128, emblemY, 10, 8, redMain);

            t.Apply();
            return t;
        }

        private static Texture2D CreateBreadSliceTex(int w, int h, bool isTop)
        {
            Texture2D t = Blank(w, h);
            Color crust = new Color(0.76f, 0.46f, 0.18f, 1f);
            Color crumb = new Color(0.99f, 0.93f, 0.74f, 1f);
            Color crumbShade = new Color(0.94f, 0.84f, 0.58f, 1f);

            int cy = isTop ? 64 : 58;
            FillOutlineRoundedBox(t, 128, cy, 198, 46, 18f, 7f, crust);
            if (isTop)
            {
                FillOutlineEllipse(t, 92, cy + 20, 52, 22, 6f, crust);
                FillOutlineEllipse(t, 164, cy + 20, 52, 22, 6f, crust);
                FillRoundedBox(t, 128, cy + 2, 184, 34, 14f, crumb);
                FillEllipse(t, 92, cy + 20, 44, 15, crumb);
                FillEllipse(t, 164, cy + 20, 44, 15, crumb);
                FillRoundedBox(t, 128, cy - 10, 178, 12, 5f, crumbShade);
            }
            else
            {
                FillRoundedBox(t, 128, cy + 2, 184, 32, 13f, crumb);
                FillRoundedBox(t, 128, cy - 9, 178, 10, 4f, crumbShade);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateCheeseSliceTex(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color cheddar = new Color(1f, 0.78f, 0.14f, 1f);
            Color melt = new Color(0.96f, 0.62f, 0.08f, 1f);
            Color shine = new Color(1f, 0.92f, 0.48f, 1f);

            // Plump glossy slice with cute melting drip in center!
            FillOutlineRoundedBox(t, 128, 66, 200, 26, 10f, 6f, cheddar);
            FillOutlineEllipse(t, 132, 42, 22, 24, 6f, cheddar);
            FillOutlineEllipse(t, 76, 52, 14, 14, 5f, melt);
            FillRoundedBox(t, 128, 67, 192, 20, 8f, cheddar);
            FillEllipse(t, 132, 43, 17, 19, cheddar);
            FillEllipse(t, 76, 53, 10, 10, cheddar);
            FillRoundedBox(t, 120, 73, 120, 6, 3f, shine);
            FillEllipse(t, 96, 63, 7, 5, melt);
            FillEllipse(t, 168, 65, 8, 5, melt);
            t.Apply();
            return t;
        }

        private static Texture2D CreateHotDogBunTex(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color bunMain = new Color(0.93f, 0.66f, 0.30f, 1f);
            Color bunShade = new Color(0.76f, 0.48f, 0.18f, 1f);
            Color bunInside = new Color(0.99f, 0.91f, 0.70f, 1f);
            Color shine = new Color(1f, 0.84f, 0.56f, 1f);

            FillOutlineRoundedBox(t, 128, 64, 204, 54, 24f, 7f, bunMain);
            FillRoundedBox(t, 128, 50, 190, 24, 12f, bunShade);
            FillRoundedBox(t, 128, 72, 184, 26, 12f, bunInside);
            FillRoundedBox(t, 118, 84, 124, 8, 4f, shine);
            t.Apply();
            return t;
        }

        private static Texture2D CreateMustardTex(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color gold = new Color(1f, 0.82f, 0.10f, 1f);
            Color hi = new Color(1f, 0.95f, 0.52f, 1f);

            for (int x = 34; x <= 222; x++)
            {
                float u = (x - 34f) / 188f;
                float cy = 55f + Mathf.Sin(u * Mathf.PI * 5f) * 18f;
                FillEllipse(t, x, cy, 13f, 13f, OutlineCol);
            }
            for (int x = 34; x <= 222; x++)
            {
                float u = (x - 34f) / 188f;
                float cy = 55f + Mathf.Sin(u * Mathf.PI * 5f) * 18f;
                FillEllipse(t, x, cy, 8f, 8f, gold);
                FillEllipse(t, x, cy + 3f, 4f, 3f, hi);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateOilBubbleTex(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color rim = new Color(1f, 0.82f, 0.24f, 0.92f);
            Color core = new Color(1f, 0.96f, 0.72f, 0.55f);
            FillEllipse(t, 32, 32, 26, 26, rim);
            FillEllipse(t, 32, 32, 20, 20, core);
            FillEllipse(t, 24, 40, 7, 6, Color.white);
            t.Apply();
            return t;
        }

        private static void UpdateFriesAssets()
        {
            Sprite rawSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/potato_raw.png");
            Sprite goldSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fries_golden.png");
            Sprite boxTraySpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fry_box.png");
            Sprite boxedPlateSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fries_boxed_plate.png");

            IngredientData raw = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_PotatoRaw.asset");
            if (raw != null)
            {
                raw.trayIconSprite = rawSpr;
                raw.assemblySprite = rawSpr;
                raw.replacesPreviousLayers = true;
                raw.customLayerSize = new Vector2(185f, 165f);
                raw.customYOffset = 46f;
                EditorUtility.SetDirty(raw);
            }

            IngredientData golden = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_FriesGolden.asset");
            if (golden != null)
            {
                golden.trayIconSprite = goldSpr;
                golden.assemblySprite = goldSpr;
                golden.replacesPreviousLayers = true;
                golden.customLayerSize = new Vector2(190f, 170f);
                golden.customYOffset = 48f;
                EditorUtility.SetDirty(golden);
            }

            IngredientData box = AssetDatabase.LoadAssetAtPath<IngredientData>("Assets/ScriptableObjects/Ingredients/Ingredient_FryBox.asset");
            if (box != null)
            {
                box.trayIconSprite = boxTraySpr;
                box.assemblySprite = boxedPlateSpr; // Overflowing crispy red-and-gold Fry Box on the plate!
                box.replacesPreviousLayers = true;
                box.customLayerSize = new Vector2(215f, 205f);
                box.customYOffset = 62f;
                EditorUtility.SetDirty(box);
            }

            RecipeData friesRec = AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Fries.asset");
            if (friesRec != null && boxedPlateSpr != null)
            {
                friesRec.finishedSprite = boxedPlateSpr;
                EditorUtility.SetDirty(friesRec);
            }
        }

        private static void PolishRestaurantScene()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null) return;
            Transform safeRoot = canvasTr.Find("SafeAreaRoot") ?? canvasTr;

            Sprite badgeDot = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_badge_dot.png");
            Sprite oilBubble = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_oil_bubble.png");
            Sprite steamSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_steam_puff.png");
            Sprite sparkleSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_sparkle.png");
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            // 1. Move DEV button cleanly to left edge opposite 3-line QuickMenuButton (never touches customers!)
            Transform devBtn = safeRoot.Find("DevModButton") ?? canvasTr.Find("DevModButton");
            if (devBtn != null)
            {
                RectTransform rt = devBtn.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.115f, 0.892f);
                rt.anchorMax = new Vector2(0.115f, 0.892f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(118f, 54f);
            }

            // 2. Move RestaurantSign cleanly onto the center of the wooden counter beam (never overlaps speech bubbles!)
            Transform sign = safeRoot.Find("RestaurantSign");
            if (sign != null)
            {
                RectTransform rt = sign.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.50f, 0.630f);
                rt.anchorMax = new Vector2(0.50f, 0.630f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(290f, 46f);
                Image si = sign.GetComponent<Image>();
                if (si != null && rounded != null)
                {
                    si.sprite = rounded;
                    si.type = Image.Type.Sliced;
                    si.color = new Color(1f, 0.96f, 0.84f, 0.98f);
                }
                sign.SetAsLastSibling();
            }

            // Keep DecorLights slightly higher above customer bubbles
            Transform lights = safeRoot.Find("DecorLights");
            if (lights != null)
            {
                RectTransform rt = lights.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.50f, 0.862f);
                rt.anchorMax = new Vector2(0.50f, 0.862f);
                rt.sizeDelta = new Vector2(960f, 42f);
                rt.anchoredPosition = Vector2.zero;
            }

            // 3. Fix ALL 4 Station Progress Bars (no more tiny squished pill!) + add StationFXAnimator!
            StationController[] stations = Object.FindObjectsByType<StationController>(FindObjectsInactive.Include);
            foreach (StationController sc in stations)
            {
                if (sc == null) continue;
                Transform card = sc.transform;
                Transform pBg = card.Find("ProgressBg");
                if (pBg != null)
                {
                    RectTransform pRt = pBg.GetComponent<RectTransform>();
                    float cardW = card.GetComponent<RectTransform>().sizeDelta.x;
                    pRt.sizeDelta = new Vector2(Mathf.Max(340f, cardW - 84f), 34f);

                    Image bgImg = pBg.GetComponent<Image>();
                    if (bgImg != null)
                    {
                        bgImg.preserveAspect = false; // KEY FIX: stops bar from shrinking to a 36px circle/pill!
                        if (rounded != null) { bgImg.sprite = rounded; bgImg.type = Image.Type.Sliced; }
                        bgImg.color = new Color(0.87f, 0.81f, 0.71f, 1f);
                    }

                    Transform pFill = pBg.Find("ProgressFill");
                    if (pFill != null)
                    {
                        Image fImg = pFill.GetComponent<Image>();
                        if (fImg != null)
                        {
                            fImg.preserveAspect = false;
                            fImg.type = Image.Type.Filled;
                            fImg.fillMethod = Image.FillMethod.Horizontal;
                        }
                    }
                }

                // Add live bubbling/steam/sparkle FX layer inside each station card!
                Transform oldFx = card.Find("StationFXLayer");
                if (oldFx != null) Object.DestroyImmediate(oldFx.gameObject);
                GameObject fxGo = new GameObject("StationFXLayer", typeof(RectTransform));
                fxGo.transform.SetParent(card, false);
                RectTransform fxRt = fxGo.GetComponent<RectTransform>();
                fxRt.anchorMin = Vector2.zero; fxRt.anchorMax = Vector2.one;
                fxRt.offsetMin = Vector2.zero; fxRt.offsetMax = Vector2.zero;
                Transform iconT = card.Find("ItemIcon");
                if (iconT != null) fxGo.transform.SetSiblingIndex(iconT.GetSiblingIndex() + 1);

                SerializedObject scSO = new SerializedObject(sc);
                StationController.StationMode m = (StationController.StationMode)scSO.FindProperty("stationMode").enumValueIndex;

                // Update Fryer raw/ready sprites immediately!
                if (m == StationController.StationMode.FryerBubble)
                {
                    scSO.FindProperty("rawSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/potato_raw.png");
                    scSO.FindProperty("readySprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fries_boxed_plate.png");
                    scSO.ApplyModifiedPropertiesWithoutUndo();
                    if (iconT != null)
                    {
                        Image ic = iconT.GetComponent<Image>();
                        if (ic != null) ic.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/potato_raw.png");
                    }
                }

                StationFXAnimator fxAnim = card.GetComponent<StationFXAnimator>() ?? card.gameObject.AddComponent<StationFXAnimator>();
                SerializedObject fxSO = new SerializedObject(fxAnim);
                fxSO.FindProperty("station").objectReferenceValue = sc;
                fxSO.FindProperty("fxContainer").objectReferenceValue = fxRt;
                fxSO.FindProperty("bubbleSprite").objectReferenceValue = oilBubble;
                fxSO.FindProperty("steamSprite").objectReferenceValue = steamSpr;
                fxSO.FindProperty("sparkleSprite").objectReferenceValue = sparkleSpr;
                fxSO.FindProperty("mode").enumValueIndex = (int)m;
                fxSO.ApplyModifiedPropertiesWithoutUndo();
            }

            // 4. Upgrade all 4 station tab CueDots into crisp round glowing dots!
            string[] tabNames = { "Tab_Counter", "Tab_Stove", "Tab_Fryer", "Tab_Drinks" };
            Transform tabBar = safeRoot.Find("StationTabBar");
            if (tabBar != null)
            {
                foreach (string tn in tabNames)
                {
                    Transform tab = tabBar.Find(tn);
                    if (tab == null) continue;
                    Transform dot = tab.Find("CueDot");
                    if (dot == null) continue;
                    RectTransform dRt = dot.GetComponent<RectTransform>();
                    dRt.anchorMin = new Vector2(0.90f, 0.80f);
                    dRt.anchorMax = new Vector2(0.90f, 0.80f);
                    dRt.pivot = new Vector2(0.5f, 0.5f);
                    dRt.anchoredPosition = Vector2.zero;
                    dRt.sizeDelta = new Vector2(28f, 28f);
                    Image dImg = dot.GetComponent<Image>();
                    if (dImg != null && badgeDot != null)
                    {
                        dImg.sprite = badgeDot;
                        dImg.color = Color.white;
                        dImg.preserveAspect = true;
                        dImg.type = Image.Type.Simple;
                    }
                }
            }

            // 5. Bring Kitchen Chef Avatar alive with gentle breathing & joyful hop!
            GameObject chefAvatar = GameObject.Find("ChefKitchenAvatar");
            if (chefAvatar != null && chefAvatar.GetComponent<KitchenChefAnimator>() == null)
            {
                chefAvatar.AddComponent<KitchenChefAnimator>();
            }

            // 6. Clean up OrderBubble text room so "French Fries" reads crisply!
            foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
            {
                if (t == null || t.name != "OrderBubble") continue;
                Transform lbl = t.Find("Label") ?? t.Find("OrderLabel");
                if (lbl != null)
                {
                    Text txt = lbl.GetComponent<Text>();
                    if (txt != null)
                    {
                        txt.fontSize = 20;
                        txt.lineSpacing = 0.92f;
                    }
                    RectTransform lRt = lbl.GetComponent<RectTransform>();
                    lRt.sizeDelta = new Vector2(126f, 82f);
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        // --- Drawing Helpers ---
        private static void DrawCapsuleFry(Texture2D t, float cx, float cy, float width, float height, float angleRad, Color fill, Color shade, Color hi)
        {
            float cs = Mathf.Cos(-angleRad), sn = Mathf.Sin(-angleRad);
            float hw = width * 0.5f, hh = height * 0.5f;
            float r = Mathf.Max(hw, hh) + 10f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - r)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + r));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - r)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + r));
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float lx = dx * cs - dy * sn;
                    float ly = dx * sn + dy * cs;
                    float clampedY = Mathf.Clamp(ly, -(hh - hw), hh - hw);
                    float dCap = Mathf.Sqrt(lx * lx + (ly - clampedY) * (ly - clampedY));
                    if (dCap > hw + 4.5f) continue;
                    if (dCap > hw)
                    {
                        t.SetPixel(x, y, OutlineCol);
                    }
                    else
                    {
                        Color c = lx > hw * 0.35f ? shade : (lx < -hw * 0.35f ? hi : fill);
                        t.SetPixel(x, y, c);
                    }
                }
            }
        }

        private static bool InEllipse(float x, float y, float cx, float cy, float rx, float ry) { float dx = (x - cx) / rx; float dy = (y - cy) / ry; return dx * dx + dy * dy <= 1f; }
        private static void FillEllipse(Texture2D t, float cx, float cy, float rx, float ry, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + rx + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + ry + 1));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) if (InEllipse(x, y, cx, cy, rx, ry)) t.SetPixel(x, y, col);
        }
        private static void FillOutlineEllipse(Texture2D t, float cx, float cy, float rx, float ry, float b, Color fill) { FillEllipse(t, cx, cy, rx + b, ry + b, OutlineCol); FillEllipse(t, cx, cy, rx, ry, fill); }
        private static void FillRoundedBox(Texture2D t, float cx, float cy, float w, float h, float r, Color col)
        {
            float hw = w * 0.5f, hh = h * 0.5f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - hw - 1)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + hw + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - hh - 1)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + hh + 1));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float dx = Mathf.Max(0f, Mathf.Abs(x - cx) - (hw - r)), dy = Mathf.Max(0f, Mathf.Abs(y - cy) - (hh - r)); if (dx * dx + dy * dy <= r * r) t.SetPixel(x, y, col); }
        }
        private static void FillOutlineRoundedBox(Texture2D t, float cx, float cy, float w, float h, float r, float b, Color fill) { FillRoundedBox(t, cx, cy, w + b * 2f, h + b * 2f, r + b, OutlineCol); FillRoundedBox(t, cx, cy, w, h, r, fill); }

        private static void SaveSprite(string assetPath, Texture2D tex)
        {
            string fullPath = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.maxTextureSize = 256;
                ti.SaveAndReimport();
            }
        }
    }
}
