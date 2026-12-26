using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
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
    /// Option B Enhancement: Adds the Interactive 30-Level Map (with earned 1-3 stars)
    /// and the Achievement & Recipe Sticker Book cleanly inside the 3-line Quick Menu!
    /// </summary>
    public static class LittleChefOptionBMapBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color FreshGreen = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);
        private static readonly Color SoftTeal = new Color(0.18f, 0.68f, 0.64f, 1f);

        [MenuItem("Little Chef/Enhancements/Option B: Add 30-Level Map & Sticker Book", false, 101)]
        public static void BuildOptionB()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null) return;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            LevelManager levelMgr = Object.FindAnyObjectByType<LevelManager>(FindObjectsInactive.Include);

            // Load achievements strictly AFTER OpenScene()!
            var achievements = new List<AchievementData>
            {
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_FirstBurger.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Happy10.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Meals100.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_Decorator.asset"),
                AssetDatabase.LoadAssetAtPath<AchievementData>("Assets/ScriptableObjects/Achievements/Achievement_MasterChef.asset")
            };

            var recipes = new List<RecipeData>
            {
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Burger.asset"),
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Cheeseburger.asset"),
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Fries.asset"),
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Sandwich.asset"),
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_HotDog.asset"),
                AssetDatabase.LoadAssetAtPath<RecipeData>("Assets/ScriptableObjects/Recipes/Recipe_Lemonade.asset")
            };

            ReplaceOld(canvasTr, "LevelMapPanel");
            ReplaceOld(canvasTr, "StickerBookPanel");

            LevelMapUI mapUI = BuildLevelMapPanel(canvasTr, uiFont, rounded, levelMgr);
            StickerBookUI stickerUI = BuildStickerBookPanel(canvasTr, uiFont, rounded, achievements, recipes);

            // Add clean buttons inside the 3-line Quick Menu card
            QuickMenuUI qmUI = Object.FindAnyObjectByType<QuickMenuUI>(FindObjectsInactive.Include);
            if (qmUI != null)
            {
                Transform qmCard = qmUI.transform.Find("QuickMenuCard");
                if (qmCard != null)
                {
                    qmCard.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 760f);
                    SetY(qmCard, "Title", 0.92f, 540f, 52f);
                    SetY(qmCard, "MenuShopButton", 0.76f, 560f, 102f);
                    SetY(qmCard, "MenuDecorButton", 0.59f, 560f, 102f);

                    ReplaceOld(qmCard, "MenuLevelMapButton");
                    ReplaceOld(qmCard, "MenuStickerBookButton");
                    Button mapBtn = Btn("MenuLevelMapButton", qmCard, uiFont, rounded, "Level Map (1–30)", FreshGreen, Color.white, 28, new Vector2(0.5f, 0.43f), new Vector2(560f, 78f));
                    Button stkBtn = Btn("MenuStickerBookButton", qmCard, uiFont, rounded, "Sticker Book & Badges", SoftTeal, Color.white, 28, new Vector2(0.5f, 0.30f), new Vector2(560f, 78f));

                    SetY(qmCard, "MenuSettingsButton", 0.18f, 560f, 68f);
                    SetY(qmCard, "CloseQuickMenu", 0.07f, 260f, 54f);

                    SerializedObject qmSO = new SerializedObject(qmUI);
                    qmSO.FindProperty("levelMapButton").objectReferenceValue = mapBtn;
                    qmSO.FindProperty("stickerBookButton").objectReferenceValue = stkBtn;
                    qmSO.FindProperty("levelMapUI").objectReferenceValue = mapUI;
                    qmSO.FindProperty("stickerBookUI").objectReferenceValue = stickerUI;
                    qmSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(qmUI);
                }
            }

            foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            {
                if (b.GetComponent<ButtonPopSFX>() == null) b.gameObject.AddComponent<ButtonPopSFX>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            Debug.Log("Option B added! Tap the 3-line menu (☰) to open Level Map (1–30) and Sticker Book!");
        }

        private static LevelMapUI BuildLevelMapPanel(Transform canvasTr, Font f, Sprite spr, LevelManager levelMgr)
        {
            GameObject panel = FullOverlay("LevelMapPanel", canvasTr);
            GameObject card = Card("MapCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(960f, 1280f));
            Txt("Title", card.transform, f, "Level Map (World 1)", 42, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.94f), new Vector2(800f, 60f));
            Text sumTxt = Txt("Summary", card.transform, f, "Total Stars Earned: 0 / 90 ★", 28, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleCenter);
            sumTxt.rectTransform.SetRect(new Vector2(0.5f, 0.885f), new Vector2(800f, 48f));

            GameObject gridObj = new GameObject("MapGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridObj.transform.SetParent(card.transform, false);
            gridObj.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.48f), new Vector2(880f, 920f));
            GridLayoutGroup g = gridObj.GetComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(160f, 134f);
            g.spacing = new Vector2(18f, 16f);
            g.childAlignment = TextAnchor.MiddleCenter;
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 5;

            Button closeBtn = Btn("CloseMap", card.transform, f, spr, "Close", SoftBlue, Color.white, 30, new Vector2(0.5f, 0.06f), new Vector2(320f, 76f));

            LevelMapUI ui = panel.AddComponent<LevelMapUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("levelManager").objectReferenceValue = levelMgr;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.FindProperty("summaryText").objectReferenceValue = sumTxt;

            SerializedProperty nodesProp = so.FindProperty("nodes");
            nodesProp.ClearArray();
            for (int i = 0; i < 30; i++)
            {
                GameObject nObj = Card($"Node_{i + 1:00}", gridObj.transform, spr, SunnyOrange, new Vector2(0.5f, 0.5f), new Vector2(160f, 134f));
                Button nb = nObj.AddComponent<Button>(); nb.targetGraphic = nObj.GetComponent<Image>();
                Text numTxt = Txt("Num", nObj.transform, f, $"{i + 1}", 36, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                numTxt.rectTransform.SetRect(new Vector2(0.5f, 0.62f), new Vector2(140f, 52f));
                Text stTxt = Txt("Stars", nObj.transform, f, "", 24, FontStyle.Bold, new Color(1f, 0.94f, 0.45f, 1f), TextAnchor.MiddleCenter);
                stTxt.rectTransform.SetRect(new Vector2(0.5f, 0.25f), new Vector2(140f, 40f));

                nodesProp.InsertArrayElementAtIndex(i);
                SerializedProperty elem = nodesProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("levelIndex").intValue = i;
                elem.FindPropertyRelative("button").objectReferenceValue = nb;
                elem.FindPropertyRelative("bgImage").objectReferenceValue = nObj.GetComponent<Image>();
                elem.FindPropertyRelative("numberText").objectReferenceValue = numTxt;
                elem.FindPropertyRelative("starsText").objectReferenceValue = stTxt;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return ui;
        }

        private static StickerBookUI BuildStickerBookPanel(Transform canvasTr, Font f, Sprite spr, List<AchievementData> achs, List<RecipeData> recs)
        {
            GameObject panel = FullOverlay("StickerBookPanel", canvasTr);
            GameObject card = Card("StickerCard", panel.transform, spr, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(940f, 1260f));
            Txt("Title", card.transform, f, "Sticker Book & Badges", 42, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.94f), new Vector2(820f, 60f));
            Text statsTxt = Txt("Stats", card.transform, f, "Meals Served: 0", 24, FontStyle.Bold, SoftTeal, TextAnchor.MiddleCenter);
            statsTxt.rectTransform.SetRect(new Vector2(0.5f, 0.885f), new Vector2(860f, 44f));

            // Food Stickers Strip (6 World 1 dishes!)
            Txt("FoodHeader", card.transform, f, "World 1 Food Stickers", 28, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.825f), new Vector2(700f, 40f));
            GameObject foodGrid = new GameObject("FoodStickers", typeof(RectTransform), typeof(GridLayoutGroup));
            foodGrid.transform.SetParent(card.transform, false);
            foodGrid.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.705f), new Vector2(880f, 220f));
            GridLayoutGroup fg = foodGrid.GetComponent<GridLayoutGroup>();
            fg.cellSize = new Vector2(276f, 100f);
            fg.spacing = new Vector2(18f, 14f);
            fg.childAlignment = TextAnchor.MiddleCenter;
            fg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            fg.constraintCount = 3;

            for (int i = 0; i < recs.Count; i++)
            {
                if (recs[i] == null) continue;
                GameObject rObj = Card($"FoodSticker_{recs[i].recipeId}", foodGrid.transform, spr, new Color(0.99f, 0.95f, 0.86f, 1f), new Vector2(0.5f, 0.5f), new Vector2(276f, 100f));
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(rObj.transform, false);
                ic.GetComponent<RectTransform>().SetRect(new Vector2(0.22f, 0.5f), new Vector2(72f, 72f));
                Image im = ic.GetComponent<Image>(); im.sprite = recs[i].finishedSprite; im.preserveAspect = true;
                Txt("Name", rObj.transform, f, recs[i].displayName, 22, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleLeft).rectTransform.SetRect(new Vector2(0.66f, 0.5f), new Vector2(160f, 64f));
            }

            // Achievement Badges
            Txt("AchHeader", card.transform, f, "Achievement Badges", 28, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.56f), new Vector2(700f, 42f));
            Button closeBtn = Btn("CloseStickers", card.transform, f, spr, "Close", SoftBlue, Color.white, 30, new Vector2(0.5f, 0.055f), new Vector2(320f, 74f));

            StickerBookUI ui = panel.AddComponent<StickerBookUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("statsHeaderText").objectReferenceValue = statsTxt;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;

            SerializedProperty rowsProp = so.FindProperty("achievementRows");
            rowsProp.ClearArray();
            for (int i = 0; i < achs.Count; i++)
            {
                if (achs[i] == null) continue;
                float y = 0.485f - i * 0.088f;
                GameObject row = Card($"AchRow_{i}", card.transform, spr, new Color(0.98f, 0.94f, 0.84f, 1f), new Vector2(0.5f, y), new Vector2(840f, 92f));
                Text tTxt = Txt("Title", row.transform, f, achs[i].title, 28, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleLeft);
                tTxt.rectTransform.SetRect(new Vector2(0.32f, 0.5f), new Vector2(480f, 56f));
                Text sTxt = Txt("Status", row.transform, f, $"0 / {achs[i].targetValue}", 24, FontStyle.Bold, SunnyOrange, TextAnchor.MiddleRight);
                sTxt.rectTransform.SetRect(new Vector2(0.80f, 0.5f), new Vector2(280f, 56f));

                rowsProp.InsertArrayElementAtIndex(i);
                SerializedProperty elem = rowsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("data").objectReferenceValue = achs[i];
                elem.FindPropertyRelative("bgImage").objectReferenceValue = row.GetComponent<Image>();
                elem.FindPropertyRelative("titleText").objectReferenceValue = tTxt;
                elem.FindPropertyRelative("statusText").objectReferenceValue = sTxt;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return ui;
        }

        private static void SetY(Transform parent, string name, float y, float w, float h)
        {
            Transform t = parent.Find(name);
            if (t != null) t.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, y), new Vector2(w, h));
        }

        private static void ReplaceOld(Transform p, string n) { Transform t = p.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        private static GameObject FullOverlay(string n, Transform p)
        {
            GameObject go = new GameObject(n, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false);
            RectTransform rt = go.GetComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.68f); return go;
        }
        private static GameObject Card(string n, Transform p, Sprite s, Color c, Vector2 a, Vector2 sz)
        {
            GameObject go = new GameObject(n, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false);
            go.GetComponent<RectTransform>().SetRect(a, sz);
            Image im = go.GetComponent<Image>(); im.sprite = s; im.type = s != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go;
        }
        private static Button Btn(string n, Transform p, Font f, Sprite s, string label, Color bg, Color fg, int fs, Vector2 a, Vector2 sz)
        {
            GameObject go = Card(n, p, s, bg, a, sz); Button b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>();
            Text t = Txt("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter);
            RectTransform rt = t.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(6, 4); rt.offsetMax = new Vector2(-6, -4);
            return b;
        }
        private static Text Txt(string n, Transform p, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al)
        {
            GameObject go = new GameObject(n, typeof(RectTransform), typeof(Text)); go.transform.SetParent(p, false);
            Text t = go.GetComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t;
        }
        private static void SetRect(this RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
    }
}
