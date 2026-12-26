using LittleChefRestaurant.Customers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Version 2.0 Step 3: Grounds Characters & Final UI Polish!
    /// - Drops customers cleanly behind the honey-oak dining counter + adds cozy wooden chair backs & crisp nameplate pills!
    /// - Places the live animated Chef inside a cozy cream-and-gold "CHEF" booth frame (no more floating on wood!).
    /// - Fixes "Cheeseburger" wrap inside speech bubbles & "Coins: 3739" single-line badge.
    /// - Separates Ingredient Tray icons & text cleanly (zero text overlapping food!).
    /// </summary>
    public static class LittleChefV2Step3GroundingBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 0.98f);
        private static readonly Color GoldTrim = new Color(0.96f, 0.74f, 0.20f, 1f);
        private static readonly Color ChairWood = new Color(0.56f, 0.34f, 0.16f, 1f);
        private static readonly Color ChairWoodRim = new Color(0.36f, 0.20f, 0.10f, 1f);

        [MenuItem("Little Chef/Version 2.0/Step 3: Ground Customers, Chef Box & UI Polish", false, 112)]
        public static void ApplyStep3Polish()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (canvasTr == null) return;
            Transform safeRoot = canvasTr.Find("SafeAreaRoot") ?? canvasTr;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            // 1. Ground Customers RIGHT behind KitchenCounter + cozy wooden chair backs + crisp nameplate pills!
            Transform kitchenCounter = safeRoot.Find("KitchenCounter");
            Transform diningArea = null;
            CustomerController[] customers = Object.FindObjectsByType<CustomerController>(FindObjectsInactive.Include);
            foreach (CustomerController cc in customers)
            {
                if (cc == null) continue;
                Transform seat = cc.transform;
                if (diningArea == null && seat.parent != null) diningArea = seat.parent;

                // Lower seat so customer's torso sits RIGHT behind the honey-oak dining counter (zero floating!)
                RectTransform sRt = seat.GetComponent<RectTransform>();
                Vector2 a = sRt.anchorMin;
                sRt.anchorMin = new Vector2(a.x, 0.34f);
                sRt.anchorMax = new Vector2(a.x, 0.34f);
                sRt.anchoredPosition = Vector2.zero;

                // Cozy wooden cafe chair back right behind the seated customer!
                DestroyChild(seat, "V2_ChairBack");
                GameObject chair = MakeImg("V2_ChairBack", seat, rounded, ChairWood, false);
                chair.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.34f), new Vector2(184f, 178f));
                chair.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                Outline col = chair.AddComponent<Outline>();
                col.effectColor = ChairWoodRim; col.effectDistance = new Vector2(3f, -3f);
                chair.transform.SetAsFirstSibling();

                Transform hl = seat.Find("SelectedHighlight");
                if (hl != null)
                {
                    hl.SetAsFirstSibling(); // Glow stays behind chair & customer!
                    hl.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.50f), new Vector2(262f, 340f));
                }

                // Crisp cream nameplate pill right along the front lip of the wooden counter!
                Transform nameTr = seat.Find("CustomerName") ?? seat.Find("NameText");
                if (nameTr != null)
                {
                    RectTransform nRt = nameTr.GetComponent<RectTransform>();
                    nRt.SetRect(new Vector2(0.5f, 0.05f), new Vector2(188f, 34f));
                    Text nt = nameTr.GetComponent<Text>();
                    if (nt != null) { nt.fontSize = 18; nt.fontStyle = FontStyle.Bold; nt.color = WarmEspresso; }

                    DestroyChild(seat, "V2_NamePill");
                    GameObject pill = MakeImg("V2_NamePill", seat, rounded, CreamCard, false);
                    pill.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.05f), new Vector2(192f, 36f));
                    pill.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                    Outline pol = pill.AddComponent<Outline>();
                    pol.effectColor = new Color(0.45f, 0.28f, 0.14f, 0.85f); pol.effectDistance = new Vector2(2f, -2f);
                    pill.transform.SetSiblingIndex(nameTr.GetSiblingIndex());
                    nameTr.SetAsLastSibling();
                }

                // Fix "Cheeseburger" awkward wrapping inside OrderBubble!
                Transform bubble = seat.Find("OrderBubble");
                if (bubble != null)
                {
                    bubble.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.88f), new Vector2(256f, 134f));
                    Transform lbl = bubble.Find("Label") ?? bubble.Find("OrderLabel");
                    if (lbl != null)
                    {
                        lbl.GetComponent<RectTransform>().SetRect(new Vector2(0.70f, 0.56f), new Vector2(142f, 78f));
                        Text lt = lbl.GetComponent<Text>();
                        if (lt != null)
                        {
                            lt.fontSize = 19;
                            lt.resizeTextForBestFit = true;
                            lt.resizeTextMinSize = 13;
                            lt.resizeTextMaxSize = 20;
                            lt.lineSpacing = 0.96f;
                        }
                    }
                    bubble.SetAsLastSibling();
                }
            }

            // Ensure DiningArea drops to meet KitchenCounter and draws BEHIND it (naturally seated!)
            if (diningArea != null && kitchenCounter != null)
            {
                RectTransform dRt = diningArea.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0f, 0.620f);
                dRt.anchorMax = new Vector2(1f, 0.885f);
                dRt.offsetMin = Vector2.zero; dRt.offsetMax = Vector2.zero;

                int counterIdx = kitchenCounter.GetSiblingIndex();
                if (diningArea.GetSiblingIndex() > counterIdx)
                {
                    diningArea.SetSiblingIndex(counterIdx);
                }

                // Keep ServiceBell & RestaurantSign right on top of the counter!
                Transform bell = safeRoot.Find("V2_ServiceBell");
                Transform sign = safeRoot.Find("RestaurantSign");
                if (bell != null) bell.SetAsLastSibling();
                if (sign != null) sign.SetAsLastSibling();
            }

            // 2. Give Kitchen Chef Avatar a cozy framed "CHEF" booth portrait card (no floating on wood!)
            Transform counterPanel = GameObject.Find("CounterPanel")?.transform;
            if (counterPanel != null)
            {
                Transform chef = counterPanel.Find("ChefKitchenAvatar");
                if (chef != null)
                {
                    DestroyChild(counterPanel, "V2_ChefBooth");
                    GameObject booth = MakeImg("V2_ChefBooth", counterPanel, rounded, CreamCard, false);
                    booth.GetComponent<RectTransform>().SetRect(new Vector2(0.105f, 0.495f), new Vector2(158f, 178f));
                    booth.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                    Outline bol = booth.AddComponent<Outline>();
                    bol.effectColor = GoldTrim; bol.effectDistance = new Vector2(4f, -4f);

                    GameObject tag = MakeImg("ChefTag", booth.transform, rounded, GoldTrim, false);
                    tag.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.08f), new Vector2(118f, 28f));
                    tag.GetComponent<Image>().type = rounded != null ? Image.Type.Sliced : Image.Type.Simple;
                    GameObject tgTxt = new GameObject("Text", typeof(RectTransform), typeof(Text));
                    tgTxt.transform.SetParent(tag.transform, false);
                    Stretch(tgTxt.GetComponent<RectTransform>());
                    Text tt = tgTxt.GetComponent<Text>();
                    tt.font = uiFont; tt.text = "CHEF"; tt.fontSize = 16; tt.fontStyle = FontStyle.Bold;
                    tt.color = WarmEspresso; tt.alignment = TextAnchor.MiddleCenter; tt.raycastTarget = false;

                    // Position Chef neatly centered inside the booth frame!
                    booth.transform.SetAsLastSibling();
                    chef.GetComponent<RectTransform>().SetRect(new Vector2(0.105f, 0.515f), new Vector2(138f, 138f));
                    chef.SetAsLastSibling();
                }

                // 3. Clean up IngredientTray button icons & labels (ZERO text overlapping food icons!)
                Transform tray = counterPanel.Find("IngredientTray");
                if (tray != null)
                {
                    for (int i = 0; i < tray.childCount; i++)
                    {
                        Transform slot = tray.GetChild(i);
                        Transform icon = slot.Find("Icon") ?? slot.Find("IngredientIcon");
                        if (icon != null)
                        {
                            RectTransform irt = icon.GetComponent<RectTransform>();
                            irt.anchorMin = new Vector2(0.10f, 0.30f);
                            irt.anchorMax = new Vector2(0.90f, 0.94f);
                            irt.offsetMin = Vector2.zero;
                            irt.offsetMax = Vector2.zero;
                            Image ii = icon.GetComponent<Image>();
                            if (ii != null) ii.preserveAspect = true;
                        }

                        Transform lbl = slot.Find("Label") ?? slot.Find("NameText");
                        if (lbl != null)
                        {
                            RectTransform lrt = lbl.GetComponent<RectTransform>();
                            lrt.anchorMin = new Vector2(0.04f, 0.02f);
                            lrt.anchorMax = new Vector2(0.96f, 0.30f);
                            lrt.offsetMin = Vector2.zero;
                            lrt.offsetMax = Vector2.zero;
                            Text lt = lbl.GetComponent<Text>();
                            if (lt != null)
                            {
                                lt.fontSize = 19;
                                lt.resizeTextForBestFit = true;
                                lt.resizeTextMinSize = 13;
                                lt.resizeTextMaxSize = 20;
                                lt.alignment = TextAnchor.MiddleCenter;
                            }
                        }
                    }
                    tray.SetAsLastSibling();
                }
            }

            // 4. Widen CoinBadge so "Coins: 3739" fits cleanly on ONE single line!
            Transform coinBadge = safeRoot.Find("CoinBadge");
            if (coinBadge != null)
            {
                coinBadge.GetComponent<RectTransform>().SetRect(new Vector2(0.18f, 0.945f), new Vector2(304f, 80f));
                Transform cTxt = coinBadge.Find("CoinsText");
                if (cTxt != null)
                {
                    Text ct = cTxt.GetComponent<Text>();
                    if (ct != null)
                    {
                        ct.resizeTextForBestFit = true;
                        ct.resizeTextMinSize = 18;
                        ct.resizeTextMaxSize = 30;
                        ct.horizontalOverflow = HorizontalWrapMode.Overflow;
                    }
                }
            }

            // 5. Fine-tune food sitting squarely on the real machines + loose golden fries in the fryer basket!
            Sprite potatoRawSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/potato_raw.png");
            Sprite friesGoldenSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Ingredients/fries_golden.png");
            foreach (LittleChefRestaurant.Cooking.StationController sc in Object.FindObjectsByType<LittleChefRestaurant.Cooking.StationController>(FindObjectsInactive.Include))
            {
                if (sc == null) continue;
                Transform ic = sc.transform.Find("ItemIcon");
                if (ic == null) continue;
                string id = sc.ReadyIngredientId;
                if (id == "patty_cooked")
                {
                    ic.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.745f), new Vector2(96f, 56f));
                }
                else if (id == "sausage_cooked")
                {
                    ic.GetComponent<RectTransform>().SetRect(new Vector2(0.50f, 0.750f), new Vector2(96f, 58f));
                }
                else if (id == "fries_golden")
                {
                    ic.GetComponent<RectTransform>().SetRect(new Vector2(0.54f, 0.715f), new Vector2(84f, 62f));
                    SerializedObject so = new SerializedObject(sc);
                    if (potatoRawSpr != null) so.FindProperty("rawSprite").objectReferenceValue = potatoRawSpr;
                    if (friesGoldenSpr != null) so.FindProperty("readySprite").objectReferenceValue = friesGoldenSpr;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Image im = ic.GetComponent<Image>();
                    if (im != null && potatoRawSpr != null) im.sprite = potatoRawSpr;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Version 2.0 Step 3 COMPLETE! Customers seated behind counter w/ chairs, Chef in cozy frame, zero text overlap!");
        }

        private static GameObject MakeImg(string name, Transform parent, Sprite spr, Color col, bool preserveAspect)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image im = go.GetComponent<Image>();
            im.sprite = spr; im.color = col; im.preserveAspect = preserveAspect; im.raycastTarget = false;
            return go;
        }

        private static void DestroyChild(Transform p, string n) { Transform t = p.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        private static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
        private static void SetRect(this RectTransform rt, Vector2 anchor, Vector2 size) { rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = size; }
    }
}
