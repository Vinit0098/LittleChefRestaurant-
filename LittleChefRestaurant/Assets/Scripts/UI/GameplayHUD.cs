using System.Collections;
using System.Text;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Renders the Phase 1 Restaurant HUD: coin counter, order steps, friendly hints,
    /// Serve/Clear controls, and the post-serve celebration panel.
    /// </summary>
    public class GameplayHUD : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CookingManager cookingManager;

        [Header("Top Bar")]
        [SerializeField] private Text coinsText;
        [SerializeField] private RectTransform coinsBadgeRect;
        [SerializeField] private Button menuButton;

        [Header("Order & Hint UI")]
        [SerializeField] private Text orderStepsText;
        [SerializeField] private Text hintText;
        [SerializeField] private Image hintBackground;

        [Header("Action Buttons")]
        [SerializeField] private Button serveButton;
        [SerializeField] private Image serveButtonImage;
        [SerializeField] private Button clearPlateButton;

        [Header("Celebration Banner")]
        [SerializeField] private GameObject celebrationPanel;
        [SerializeField] private Text celebrationText;
        [SerializeField] private Button newOrderButton;
        [SerializeField] private Button celebrationMenuButton;

        private ActiveOrder currentOrder;
        private int currentStepCount;
        private Coroutine coinPulseRoutine;

        private static readonly Color ServeReadyColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color ServeWaitingColor = new Color(0.62f, 0.67f, 0.70f, 1f);
        private static readonly Color HintNormalColor = new Color(1f, 0.96f, 0.82f, 1f);
        private static readonly Color HintReadyColor = new Color(0.84f, 0.98f, 0.85f, 1f);

        private void Awake()
        {
            if (serveButton != null) serveButton.onClick.AddListener(HandleServeClicked);
            if (clearPlateButton != null) clearPlateButton.onClick.AddListener(HandleClearClicked);
            if (menuButton != null) menuButton.onClick.AddListener(HandleMenuClicked);
            if (newOrderButton != null) newOrderButton.onClick.AddListener(HandleNewOrderClicked);
            if (celebrationMenuButton != null) celebrationMenuButton.onClick.AddListener(HandleMenuClicked);

            if (celebrationPanel != null)
            {
                celebrationPanel.SetActive(false);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnCoinsChanged += HandleCoinsChanged;
            GameEvents.OnOrderCreated += HandleOrderCreated;
            GameEvents.OnOrderServed += HandleOrderServed;
            GameEvents.OnHintRequested += ShowHint;
            GameEvents.OnPlateProgressChanged += HandlePlateProgressChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnCoinsChanged -= HandleCoinsChanged;
            GameEvents.OnOrderCreated -= HandleOrderCreated;
            GameEvents.OnOrderServed -= HandleOrderServed;
            GameEvents.OnHintRequested -= ShowHint;
            GameEvents.OnPlateProgressChanged -= HandlePlateProgressChanged;
        }

        private void OnDestroy()
        {
            if (serveButton != null) serveButton.onClick.RemoveListener(HandleServeClicked);
            if (clearPlateButton != null) clearPlateButton.onClick.RemoveListener(HandleClearClicked);
            if (menuButton != null) menuButton.onClick.RemoveListener(HandleMenuClicked);
            if (newOrderButton != null) newOrderButton.onClick.RemoveListener(HandleNewOrderClicked);
            if (celebrationMenuButton != null) celebrationMenuButton.onClick.RemoveListener(HandleMenuClicked);
        }

        public void ShowHint(string message)
        {
            if (hintText != null)
            {
                hintText.text = message;
            }

            if (hintBackground != null)
            {
                bool ready = cookingManager != null && cookingManager.IsRecipeComplete;
                hintBackground.color = ready ? HintReadyColor : HintNormalColor;
            }
        }

        private void HandleCoinsChanged(int newBalance)
        {
            if (coinsText != null)
            {
                coinsText.text = $"Coins: {newBalance}";
            }

            if (coinsBadgeRect != null)
            {
                if (coinPulseRoutine != null) StopCoroutine(coinPulseRoutine);
                coinPulseRoutine = StartCoroutine(CoinPulseRoutine());
            }
        }

        private void HandleOrderCreated(ActiveOrder order)
        {
            currentOrder = order;
            currentStepCount = 0;

            if (celebrationPanel != null)
            {
                celebrationPanel.SetActive(false);
            }

            if (serveButton != null)
            {
                serveButton.interactable = true;
            }

            UpdateStepsChecklist();
            UpdateServeButtonVisual(false);
        }

        private void HandlePlateProgressChanged(int currentCount, int requiredCount)
        {
            currentStepCount = currentCount;
            UpdateStepsChecklist();
            bool ready = requiredCount > 0 && currentCount >= requiredCount;
            UpdateServeButtonVisual(ready);
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            if (serveButton != null)
            {
                serveButton.interactable = false;
            }

            UpdateServeButtonVisual(false);

            if (celebrationPanel != null)
            {
                celebrationPanel.SetActive(true);
            }

            if (celebrationText != null)
            {
                string customerName = order != null && order.customer != null ? order.customer.displayName : "Customer";
                string recipeName = order != null && order.recipe != null ? order.recipe.displayName : "Burger";
                celebrationText.text = $"Yum! {customerName} loved your {recipeName}!\n+{coinsAwarded} Gold Coins";
            }
        }

        private void UpdateStepsChecklist()
        {
            if (orderStepsText == null || currentOrder == null || currentOrder.recipe == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(currentOrder.recipe.displayName);
            sb.Append(" Recipe:\n");

            var steps = currentOrder.recipe.requiredSteps;
            for (int i = 0; i < steps.Count; i++)
            {
                string name = steps[i] != null ? steps[i].displayName : "?";
                if (i > 0) sb.Append("  →  ");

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

        private void UpdateServeButtonVisual(bool isReady)
        {
            if (serveButtonImage != null)
            {
                serveButtonImage.color = isReady ? ServeReadyColor : ServeWaitingColor;
            }
        }

        private void HandleServeClicked()
        {
            if (cookingManager != null)
            {
                cookingManager.TryServeCurrentOrder();
            }
        }

        private void HandleClearClicked()
        {
            if (cookingManager != null)
            {
                cookingManager.ClearPlate();
            }
        }

        private void HandleNewOrderClicked()
        {
            if (gameManager != null)
            {
                gameManager.StartNewStarterOrder();
            }
        }

        private void HandleMenuClicked()
        {
            if (gameManager != null)
            {
                gameManager.ReturnToMainMenu();
            }
            else
            {
                SceneLoader.LoadMainMenu();
            }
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
