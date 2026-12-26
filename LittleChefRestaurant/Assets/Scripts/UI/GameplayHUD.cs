using System.Collections;
using System.Collections.Generic;
using System.Text;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Renders the Phase 3 Restaurant HUD: coin balance, FIFO order queue strip,
    /// combo progress & step checklist, friendly hint bar, station switcher tabs with
    /// next-step glow cues, dynamic 6-slot ingredient tray, and Clear / Serve controls.
    /// </summary>
    public class GameplayHUD : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private KitchenController kitchenController;
        [SerializeField] private CookingManager cookingManager;

        [Header("Top Bar")]
        [SerializeField] private Text coinsText;
        [SerializeField] private RectTransform coinsBadgeRect;
        [SerializeField] private Text levelProgressText;
        [SerializeField] private Button menuButton;
        [SerializeField] private List<OrderBubbleUI> queueCards = new List<OrderBubbleUI>();

        [Header("Order & Hint UI")]
        [SerializeField] private Text orderStepsText;
        [SerializeField] private Text hintText;
        [SerializeField] private Image hintBackground;

        [Header("Station Tabs")]
        [SerializeField] private Button counterTabButton;
        [SerializeField] private Button stoveTabButton;
        [SerializeField] private Button fryerTabButton;
        [SerializeField] private Button drinkTabButton;
        [SerializeField] private Image counterTabBg;
        [SerializeField] private Image stoveTabBg;
        [SerializeField] private Image fryerTabBg;
        [SerializeField] private Image drinkTabBg;
        [SerializeField] private GameObject counterCueDot;
        [SerializeField] private GameObject stoveCueDot;
        [SerializeField] private GameObject fryerCueDot;
        [SerializeField] private GameObject drinkCueDot;

        [Header("Dynamic Ingredient Tray (6 large buttons)")]
        [SerializeField] private List<IngredientController> trayButtons = new List<IngredientController>();
        [SerializeField] private List<IngredientData> allWorld1Ingredients = new List<IngredientData>();

        [Header("Action Buttons")]
        [SerializeField] private Button serveButton;
        [SerializeField] private Image serveButtonImage;
        [SerializeField] private Button clearPlateButton;

        private ActiveOrder currentOrder;
        private int currentStepCount;
        private StationType activeStation = StationType.Counter;
        private StationType suggestedStation = StationType.Counter;
        private Coroutine coinPulseRoutine;

        private static readonly Color ServeReadyColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color ServeWaitingColor = new Color(0.62f, 0.67f, 0.70f, 1f);
        private static readonly Color HintNormalColor = new Color(1f, 0.96f, 0.82f, 1f);
        private static readonly Color HintReadyColor = new Color(0.84f, 0.98f, 0.85f, 1f);
        private static readonly Color TabActiveColor = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color TabInactiveColor = new Color(0.96f, 0.91f, 0.81f, 1f);

        private void Awake()
        {
            if (serveButton != null) serveButton.onClick.AddListener(HandleServeClicked);
            if (clearPlateButton != null) clearPlateButton.onClick.AddListener(HandleClearClicked);
            if (menuButton != null) menuButton.onClick.AddListener(HandleMenuClicked);

            if (counterTabButton != null) counterTabButton.onClick.AddListener(() => SwitchStation(StationType.Counter));
            if (stoveTabButton != null) stoveTabButton.onClick.AddListener(() => SwitchStation(StationType.Stove));
            if (fryerTabButton != null) fryerTabButton.onClick.AddListener(() => SwitchStation(StationType.Fryer));
            if (drinkTabButton != null) drinkTabButton.onClick.AddListener(() => SwitchStation(StationType.DrinkStation));
        }

        private void OnEnable()
        {
            GameEvents.OnCoinsChanged += HandleCoinsChanged;
            GameEvents.OnOrderSelected += HandleOrderSelected;
            GameEvents.OnOrderQueueChanged += HandleQueueChanged;
            GameEvents.OnOrderServed += HandleOrderServed;
            GameEvents.OnHintRequested += ShowHint;
            GameEvents.OnPlateProgressChanged += HandlePlateProgressChanged;
            GameEvents.OnStationChanged += HandleStationChanged;
            GameEvents.OnSuggestedStationChanged += HandleSuggestedStationChanged;
            GameEvents.OnStationItemReady += HandleStationItemReady;
            GameEvents.OnLevelStarted += HandleLevelStarted;
            GameEvents.OnLevelProgressChanged += HandleLevelProgressChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnCoinsChanged -= HandleCoinsChanged;
            GameEvents.OnOrderSelected -= HandleOrderSelected;
            GameEvents.OnOrderQueueChanged -= HandleQueueChanged;
            GameEvents.OnOrderServed -= HandleOrderServed;
            GameEvents.OnHintRequested -= ShowHint;
            GameEvents.OnPlateProgressChanged -= HandlePlateProgressChanged;
            GameEvents.OnStationChanged -= HandleStationChanged;
            GameEvents.OnSuggestedStationChanged -= HandleSuggestedStationChanged;
            GameEvents.OnStationItemReady -= HandleStationItemReady;
            GameEvents.OnLevelStarted -= HandleLevelStarted;
            GameEvents.OnLevelProgressChanged -= HandleLevelProgressChanged;
        }

        private void OnDestroy()
        {
            if (serveButton != null) serveButton.onClick.RemoveListener(HandleServeClicked);
            if (clearPlateButton != null) clearPlateButton.onClick.RemoveListener(HandleClearClicked);
            if (menuButton != null) menuButton.onClick.RemoveListener(HandleMenuClicked);
        }

        public void ShowHint(string message)
        {
            if (hintText != null) hintText.text = message;
            if (hintBackground != null)
            {
                bool ready = cookingManager != null && cookingManager.IsRecipeComplete;
                hintBackground.color = ready ? HintReadyColor : HintNormalColor;
            }
        }

        private void SwitchStation(StationType target)
        {
            if (kitchenController != null)
            {
                kitchenController.SwitchToStation(target);
            }
        }

        private void HandleCoinsChanged(int newBalance)
        {
            if (coinsText != null) coinsText.text = $"Coins: {newBalance}";
            if (coinsBadgeRect != null)
            {
                if (coinPulseRoutine != null) StopCoroutine(coinPulseRoutine);
                coinPulseRoutine = StartCoroutine(CoinPulseRoutine());
            }
        }

        private void HandleOrderSelected(ActiveOrder order)
        {
            currentOrder = order;
            currentStepCount = (cookingManager != null && cookingManager.ActiveOrder == order)
                ? cookingManager.CurrentStepIndex
                : 0;
            RebuildIngredientTray(order);
            UpdateStepsChecklist();
            UpdateServeButtonVisual();
            RefreshQueueStrip();
        }

        private void HandleQueueChanged(IReadOnlyList<ActiveOrder> queue)
        {
            RefreshQueueStrip();
        }

        private void HandlePlateProgressChanged(int currentCount, int requiredCount)
        {
            currentStepCount = currentCount;
            if (currentOrder != null && currentOrder.recipe != null && currentOrder.recipe.HasComboItems)
            {
                RebuildIngredientTray(currentOrder);
            }

            UpdateStepsChecklist();
            UpdateServeButtonVisual();
            UpdateTrayReadinessVisuals();
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            RefreshQueueStrip();
            UpdateServeButtonVisual();
        }

        private void HandleStationChanged(StationType station)
        {
            activeStation = station;
            UpdateTabVisuals();
        }

        private void HandleSuggestedStationChanged(StationType station)
        {
            suggestedStation = station;
            UpdateTabVisuals();
        }

        private void HandleStationItemReady(string ingredientId)
        {
            UpdateTrayReadinessVisuals();
        }

        private int currentLevelNum = 1;
        private void HandleLevelStarted(LittleChefRestaurant.Progression.LevelData level)
        {
            currentLevelNum = level != null ? level.levelNumber : 1;
            HandleLevelProgressChanged(0, level != null ? level.targetCustomersToServe : 0);
        }

        private void HandleLevelProgressChanged(int served, int target)
        {
            if (levelProgressText != null)
            {
                levelProgressText.text = $"Lv {currentLevelNum}  •  {served}/{target}";
            }
        }

        private void RefreshQueueStrip()
        {
            if (orderManager == null) return;
            IReadOnlyList<ActiveOrder> queue = orderManager.ActiveOrders;
            for (int i = 0; i < queueCards.Count; i++)
            {
                if (queueCards[i] == null) continue;
                if (i < queue.Count)
                {
                    ActiveOrder o = queue[i];
                    bool selected = orderManager.CurrentOrder != null && orderManager.CurrentOrder.orderId == o.orderId;
                    queueCards[i].Bind(o, selected, clicked => orderManager.SelectOrder(clicked));
                }
                else
                {
                    queueCards[i].Bind(null, false, null);
                }
            }
        }

        private void RebuildIngredientTray(ActiveOrder targetOrder)
        {
            // Do not rely on event subscription order: fall back directly to the order's active sub-recipe.
            RecipeData subRecipe = (cookingManager != null && cookingManager.ActiveOrder == targetOrder && cookingManager.ActiveSubRecipe != null)
                ? cookingManager.ActiveSubRecipe
                : (targetOrder != null ? targetOrder.GetCurrentActiveSubRecipe() : null);
            if (subRecipe == null || trayButtons == null || trayButtons.Count == 0)
            {
                return;
            }

            List<IngredientData> displayList = new List<IngredientData>();
            if (subRecipe.requiredSteps != null)
            {
                foreach (IngredientData ing in subRecipe.requiredSteps)
                {
                    if (ing != null && !displayList.Contains(ing))
                    {
                        displayList.Add(ing);
                    }
                }
            }

            // Include Cheese as an educational decoy on plain Burger (Override 1: NO cheese!).
            if (subRecipe.recipeId == "burger")
            {
                IngredientData cheese = allWorld1Ingredients.Find(i => i != null && i.ingredientId == "cheese");
                if (cheese != null && !displayList.Contains(cheese))
                {
                    int insertAt = Mathf.Min(3, displayList.Count);
                    displayList.Insert(insertAt, cheese);
                }
            }

            // Pad nicely up to 6 slots with friendly extras if the dish has fewer than 6 items.
            for (int i = 0; i < allWorld1Ingredients.Count && displayList.Count < trayButtons.Count; i++)
            {
                IngredientData extra = allWorld1Ingredients[i];
                if (extra != null && !displayList.Contains(extra))
                {
                    displayList.Add(extra);
                }
            }

            for (int i = 0; i < trayButtons.Count; i++)
            {
                if (trayButtons[i] == null) continue;
                IngredientData data = i < displayList.Count ? displayList[i] : null;
                trayButtons[i].Configure(data, cookingManager);
            }

            UpdateTrayReadinessVisuals();
        }

        private void UpdateTrayReadinessVisuals()
        {
            if (kitchenController == null) return;
            for (int i = 0; i < trayButtons.Count; i++)
            {
                IngredientController ctrl = trayButtons[i];
                if (ctrl == null || ctrl.IngredientData == null) continue;
                IngredientData d = ctrl.IngredientData;
                bool needsPrep = d.requiresCooking && d.requiredPrepStation != StationType.None && d.requiredPrepStation != StationType.Counter;
                bool ready = !needsPrep || kitchenController.IsPreparedItemReady(d.ingredientId);
                ctrl.SetReadyTint(needsPrep && !ready);
            }
        }

        private void UpdateStepsChecklist()
        {
            if (orderStepsText == null) return;
            if (currentOrder == null || currentOrder.recipe == null)
            {
                orderStepsText.text = "Waiting for next happy customer...";
                return;
            }

            RecipeData subRecipe = (cookingManager != null && cookingManager.ActiveOrder == currentOrder && cookingManager.ActiveSubRecipe != null)
                ? cookingManager.ActiveSubRecipe
                : currentOrder.GetCurrentActiveSubRecipe();
            if (subRecipe == null) return;

            StringBuilder sb = new StringBuilder();
            if (currentOrder.recipe.HasComboItems)
            {
                sb.Append($"<b>{currentOrder.recipe.displayName}:</b> ");
                for (int i = 0; i < currentOrder.recipe.comboSubRecipes.Count; i++)
                {
                    RecipeData sub = currentOrder.recipe.comboSubRecipes[i];
                    bool done = i < currentOrder.comboItemsDone.Count && currentOrder.comboItemsDone[i];
                    if (i > 0) sb.Append("  |  ");
                    sb.Append(done ? $"<color=#1E7E34>✓ {sub.displayName}</color>" : sub.displayName);
                }
                sb.Append("\n");
            }
            else
            {
                sb.Append($"<b>{currentOrder.customer.displayName} — {subRecipe.displayName}:</b>\n");
            }

            for (int i = 0; i < subRecipe.requiredSteps.Count; i++)
            {
                IngredientData step = subRecipe.requiredSteps[i];
                string name = step != null ? step.displayName : "?";
                if (i > 0) sb.Append(" → ");

                if (i < currentStepCount)
                {
                    sb.Append($"<color=#1E7E34>✓ {name}</color>");
                }
                else if (i == currentStepCount)
                {
                    sb.Append($"<color=#C66B00><b>{name}</b></color>");
                }
                else
                {
                    sb.Append($"<color=#5A534B>{name}</color>");
                }
            }

            orderStepsText.text = sb.ToString();
        }

        private void UpdateServeButtonVisual()
        {
            bool ready = cookingManager != null && cookingManager.IsRecipeComplete;
            if (serveButtonImage != null)
            {
                serveButtonImage.color = ready ? ServeReadyColor : ServeWaitingColor;
            }

            if (serveButton != null)
            {
                serveButton.interactable = currentOrder != null && !currentOrder.isServed;
            }
        }

        private void UpdateTabVisuals()
        {
            if (counterTabBg != null) counterTabBg.color = activeStation == StationType.Counter ? TabActiveColor : TabInactiveColor;
            if (stoveTabBg != null) stoveTabBg.color = activeStation == StationType.Stove ? TabActiveColor : TabInactiveColor;
            if (fryerTabBg != null) fryerTabBg.color = activeStation == StationType.Fryer ? TabActiveColor : TabInactiveColor;
            if (drinkTabBg != null) drinkTabBg.color = activeStation == StationType.DrinkStation ? TabActiveColor : TabInactiveColor;

            if (counterCueDot != null) counterCueDot.SetActive(suggestedStation == StationType.Counter && activeStation != StationType.Counter);
            if (stoveCueDot != null) stoveCueDot.SetActive(suggestedStation == StationType.Stove && activeStation != StationType.Stove);
            if (fryerCueDot != null) fryerCueDot.SetActive(suggestedStation == StationType.Fryer && activeStation != StationType.Fryer);
            if (drinkCueDot != null) drinkCueDot.SetActive(suggestedStation == StationType.DrinkStation && activeStation != StationType.DrinkStation);
        }

        private void HandleServeClicked()
        {
            if (cookingManager != null) cookingManager.TryServeCurrentOrder();
        }

        private void HandleClearClicked()
        {
            if (cookingManager != null) cookingManager.ClearPlate();
        }

        private void HandleMenuClicked()
        {
            if (gameManager != null) gameManager.ReturnToMainMenu();
            else SceneLoader.LoadMainMenu();
        }

        private IEnumerator CoinPulseRoutine()
        {
            float elapsed = 0f;
            const float duration = 0.28f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                float scale = t < 0.45f
                    ? Mathf.Lerp(1f, 1.24f, t / 0.45f)
                    : Mathf.Lerp(1.24f, 1f, (t - 0.45f) / 0.55f);
                coinsBadgeRect.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            coinsBadgeRect.localScale = Vector3.one;
            coinPulseRoutine = null;
        }
    }
}
