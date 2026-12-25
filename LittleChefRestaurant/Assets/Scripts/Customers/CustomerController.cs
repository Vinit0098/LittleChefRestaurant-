using System.Collections;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Customers
{
    /// <summary>
    /// Controls a customer's visible state, speech bubble, and playful idle/happy reactions.
    /// </summary>
    public class CustomerController : MonoBehaviour
    {
        [SerializeField] private Image characterImage;
        [SerializeField] private GameObject orderBubbleRoot;
        [SerializeField] private Image orderFoodIcon;
        [SerializeField] private Text orderLabelText;
        [SerializeField] private Text customerNameText;

        private RectTransform characterRect;
        private Vector2 baseAnchoredPos;
        private CustomerData currentCustomer;
        private Coroutine reactionRoutine;

        public CustomerState CurrentState { get; private set; } = CustomerState.Entering;

        private void Awake()
        {
            if (characterImage != null)
            {
                characterRect = characterImage.rectTransform;
                baseAnchoredPos = characterRect.anchoredPosition;
            }
        }

        private void Update()
        {
            if (characterRect == null || reactionRoutine != null)
            {
                return;
            }

            // Gentle cozy breathing bob while waiting or showing order.
            float bob = Mathf.Sin(Time.unscaledTime * 2.4f) * 6f;
            characterRect.anchoredPosition = baseAnchoredPos + new Vector2(0f, bob);
        }

        public void SetupAndShowOrder(CustomerData data, ActiveOrder order)
        {
            currentCustomer = data;
            CurrentState = CustomerState.ShowingOrder;

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
                reactionRoutine = null;
            }

            if (characterImage != null && data != null)
            {
                characterImage.sprite = data.idleSprite;
                characterImage.preserveAspect = true;
            }

            if (customerNameText != null && data != null)
            {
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
                orderLabelText.text = $"1x {order.recipe.displayName}\n+{order.rewardCoins} coins";
            }

            CurrentState = CustomerState.Waiting;
        }

        public void ReceiveFoodAndCelebrate()
        {
            CurrentState = CustomerState.Reacting;

            if (characterImage != null && currentCustomer != null && currentCustomer.happySprite != null)
            {
                characterImage.sprite = currentCustomer.happySprite;
            }

            if (orderLabelText != null)
            {
                orderLabelText.text = "Yum!\nThank you!";
            }

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
            }

            reactionRoutine = StartCoroutine(HappyJumpRoutine());
        }

        private IEnumerator HappyJumpRoutine()
        {
            if (characterRect == null)
            {
                yield break;
            }

            for (int jump = 0; jump < 2; jump++)
            {
                float elapsed = 0f;
                const float duration = 0.28f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = elapsed / duration;
                    float height = Mathf.Sin(t * Mathf.PI) * 32f;
                    characterRect.anchoredPosition = baseAnchoredPos + new Vector2(0f, height);
                    yield return null;
                }
            }

            characterRect.anchoredPosition = baseAnchoredPos;
            reactionRoutine = null;
        }
    }
}
