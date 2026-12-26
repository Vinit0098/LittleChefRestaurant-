using System;
using System.Collections;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Customers
{
    /// <summary>
    /// Runs an animal customer's state machine (Enter -> TakeSeat -> ShowOrder -> Wait ->
    /// ReceiveFood -> Eat -> React -> Leave), forgiving patience bar, and tap-to-select behavior.
    /// </summary>
    public class CustomerController : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private Image characterImage;
        [SerializeField] private GameObject orderBubbleRoot;
        [SerializeField] private Image orderFoodIcon;
        [SerializeField] private Text orderLabelText;
        [SerializeField] private Text customerNameText;
        [SerializeField] private Image patienceFillImage;
        [SerializeField] private Image selectedHighlight;
        [SerializeField] private Button selectButton;

        private RectTransform characterRect;
        private Vector2 baseAnchoredPos;
        private CustomerData currentCustomer;
        private ActiveOrder assignedOrder;
        private Coroutine reactionRoutine;
        private Action<ActiveOrder> onSelectedCallback;

        public CustomerState CurrentState { get; private set; } = CustomerState.Leaving;
        public ActiveOrder AssignedOrder => assignedOrder;
        public bool IsActiveCustomer => assignedOrder != null && !assignedOrder.isServed && CurrentState != CustomerState.Leaving;

        private static readonly Color PatienceGood = new Color(0.28f, 0.78f, 0.36f, 1f);
        private static readonly Color PatienceMid = new Color(0.97f, 0.72f, 0.20f, 1f);
        private static readonly Color PatienceGentle = new Color(0.95f, 0.56f, 0.36f, 1f);

        private void Awake()
        {
            if (characterImage != null)
            {
                characterRect = characterImage.rectTransform;
                baseAnchoredPos = characterRect.anchoredPosition;
            }

            if (selectButton != null)
            {
                selectButton.onClick.AddListener(HandleClicked);
            }

            HideEmptySeat();
        }

        private void OnDestroy()
        {
            if (selectButton != null)
            {
                selectButton.onClick.RemoveListener(HandleClicked);
            }
        }

        private void Update()
        {
            if (assignedOrder == null || CurrentState == CustomerState.Leaving)
            {
                return;
            }

            // Gentle breathing bob while waiting.
            if (characterRect != null && reactionRoutine == null)
            {
                float bob = Mathf.Sin(Time.unscaledTime * 2.4f + assignedOrder.orderId) * 5f;
                characterRect.anchoredPosition = baseAnchoredPos + new Vector2(0f, bob);
            }

            // Update forgiving patience bar smoothly.
            if (patienceFillImage != null && !assignedOrder.isServed)
            {
                float ratio = assignedOrder.PatienceRatio;
                patienceFillImage.fillAmount = ratio;
                patienceFillImage.color = ratio > 0.55f ? PatienceGood : (ratio > 0.25f ? PatienceMid : PatienceGentle);
            }
        }

        public void SetSelectCallback(Action<ActiveOrder> callback)
        {
            onSelectedCallback = callback;
        }

        public void SetupAndShowOrder(CustomerData data, ActiveOrder order)
        {
            currentCustomer = data;
            assignedOrder = order;
            CurrentState = CustomerState.Entering;

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
                reactionRoutine = null;
            }

            if (characterImage != null)
            {
                characterImage.gameObject.SetActive(true);
                characterImage.sprite = data != null ? data.idleSprite : null;
                characterImage.preserveAspect = true;
            }

            if (customerNameText != null && data != null)
            {
                customerNameText.gameObject.SetActive(true);
                customerNameText.text = data.displayName;
            }

            if (orderBubbleRoot != null)
            {
                orderBubbleRoot.SetActive(true);
            }

            if (orderFoodIcon != null && order != null && order.recipe != null && order.recipe.finishedSprite != null)
            {
                orderFoodIcon.sprite = order.recipe.finishedSprite;
                orderFoodIcon.preserveAspect = true;
            }

            if (orderLabelText != null && order != null && order.recipe != null)
            {
                string shortName = order.recipe.isCombo ? "Combo!" : order.recipe.displayName;
                string vipTag = order.isVip ? "VIP 2x!\n" : "";
                orderLabelText.text = $"{vipTag}{shortName}\n+{order.rewardCoins}";
            }

            if (orderBubbleRoot != null)
            {
                Image bubbleImg = orderBubbleRoot.GetComponent<Image>();
                if (bubbleImg != null)
                {
                    bubbleImg.color = (order != null && order.isVip)
                        ? new Color(1f, 0.92f, 0.56f, 1f)
                        : new Color(1f, 0.98f, 0.93f, 1f);
                }
            }

            if (patienceFillImage != null)
            {
                patienceFillImage.fillAmount = 1f;
                patienceFillImage.color = PatienceGood;
            }

            if (selectButton != null)
            {
                selectButton.interactable = true;
            }

            CurrentState = CustomerState.Waiting;
            reactionRoutine = StartCoroutine(EnterPopRoutine());
        }

        public void SetSelectedHighlight(bool isSelected)
        {
            if (selectedHighlight != null)
            {
                selectedHighlight.enabled = isSelected;
            }
        }

        public void ReceiveFoodAndCelebrate()
        {
            ReceiveFoodAndLeave(null);
        }

        public void ReceiveFoodAndLeave(Action onLeftCallback)
        {
            CurrentState = CustomerState.Eating;
            SetSelectedHighlight(false);

            if (selectButton != null)
            {
                selectButton.interactable = false;
            }

            if (characterImage != null && currentCustomer != null && currentCustomer.happySprite != null)
            {
                characterImage.sprite = currentCustomer.happySprite;
            }

            if (orderLabelText != null)
            {
                orderLabelText.text = "Yum!\nThanks!";
            }

            if (patienceFillImage != null)
            {
                patienceFillImage.fillAmount = 1f;
                patienceFillImage.color = PatienceGood;
            }

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
            }

            reactionRoutine = StartCoroutine(CelebrateAndLeaveRoutine(onLeftCallback));
        }

        public void HideEmptySeat()
        {
            assignedOrder = null;
            CurrentState = CustomerState.Leaving;
            SetSelectedHighlight(false);

            if (characterImage != null) characterImage.gameObject.SetActive(false);
            if (customerNameText != null) customerNameText.gameObject.SetActive(false);
            if (orderBubbleRoot != null) orderBubbleRoot.SetActive(false);
            if (selectButton != null) selectButton.interactable = false;
        }

        private void HandleClicked()
        {
            if (assignedOrder != null && !assignedOrder.isServed)
            {
                onSelectedCallback?.Invoke(assignedOrder);
            }
        }

        private IEnumerator EnterPopRoutine()
        {
            if (characterRect == null)
            {
                reactionRoutine = null;
                yield break;
            }

            float elapsed = 0f;
            const float duration = 0.30f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - (1f - t) * (1f - t);
                characterRect.anchoredPosition = baseAnchoredPos + new Vector2(0f, (1f - eased) * -45f);
                float scale = Mathf.Lerp(0.75f, 1f, eased);
                characterRect.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            characterRect.anchoredPosition = baseAnchoredPos;
            characterRect.localScale = Vector3.one;
            reactionRoutine = null;
        }

        private IEnumerator CelebrateAndLeaveRoutine(Action onLeftCallback)
        {
            if (characterRect != null)
            {
                // Happy eating + joyful double bounce!
                CurrentState = CustomerState.Reacting;
                for (int jump = 0; jump < 2; jump++)
                {
                    float elapsed = 0f;
                    const float duration = 0.28f;
                    while (elapsed < duration)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float t = elapsed / duration;
                        float height = Mathf.Sin(t * Mathf.PI) * 28f;
                        characterRect.anchoredPosition = baseAnchoredPos + new Vector2(0f, height);
                        yield return null;
                    }
                }

                yield return new WaitForSeconds(0.55f);

                // Smooth fade/shrink departure
                CurrentState = CustomerState.Leaving;
                float outElapsed = 0f;
                const float outDuration = 0.28f;
                while (outElapsed < outDuration)
                {
                    outElapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(outElapsed / outDuration);
                    float scale = Mathf.Lerp(1f, 0.2f, t);
                    characterRect.localScale = new Vector3(scale, scale, 1f);
                    yield return null;
                }

                characterRect.localScale = Vector3.one;
                characterRect.anchoredPosition = baseAnchoredPos;
            }

            HideEmptySeat();
            reactionRoutine = null;
            onLeftCallback?.Invoke();
        }
    }
}
