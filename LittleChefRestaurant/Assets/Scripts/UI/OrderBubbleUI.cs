using System;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Compact clickable order card used in the top FIFO order queue strip.
    /// Shows dish icon, coin reward, gentle patience bar, and selected highlight.
    /// </summary>
    public class OrderBubbleUI : MonoBehaviour
    {
        [SerializeField] private Button cardButton;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image foodIconImage;
        [SerializeField] private Image patienceFillImage;
        [SerializeField] private Text rewardText;

        private ActiveOrder boundOrder;
        private Action<ActiveOrder> onClicked;

        private static readonly Color NormalBg = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SelectedBg = new Color(1f, 0.91f, 0.62f, 1f);
        private static readonly Color VipBg = new Color(1f, 0.90f, 0.48f, 1f);
        private static readonly Color VipSelectedBg = new Color(1f, 0.80f, 0.24f, 1f);
        private static readonly Color PatienceGood = new Color(0.28f, 0.78f, 0.36f, 1f);
        private static readonly Color PatienceMid = new Color(0.97f, 0.72f, 0.20f, 1f);
        private static readonly Color PatienceGentle = new Color(0.95f, 0.56f, 0.36f, 1f);

        private void Awake()
        {
            if (cardButton != null)
            {
                cardButton.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (cardButton != null)
            {
                cardButton.onClick.RemoveListener(HandleClick);
            }
        }

        private void Update()
        {
            if (boundOrder == null || patienceFillImage == null) return;
            float ratio = boundOrder.PatienceRatio;
            patienceFillImage.fillAmount = ratio;
            patienceFillImage.color = ratio > 0.55f ? PatienceGood : (ratio > 0.25f ? PatienceMid : PatienceGentle);
        }

        public void Bind(ActiveOrder order, bool isSelected, Action<ActiveOrder> clickCallback)
        {
            boundOrder = order;
            onClicked = clickCallback;

            if (order == null)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            if (backgroundImage != null)
            {
                backgroundImage.color = order.isVip
                    ? (isSelected ? VipSelectedBg : VipBg)
                    : (isSelected ? SelectedBg : NormalBg);
            }

            if (foodIconImage != null && order.recipe != null && order.recipe.finishedSprite != null)
            {
                foodIconImage.sprite = order.recipe.finishedSprite;
                foodIconImage.preserveAspect = true;
            }

            if (rewardText != null)
            {
                string prefix = order.isVip ? "VIP\n" : (order.recipe != null && order.recipe.isCombo ? "Combo\n" : "");
                rewardText.text = $"{prefix}+{order.rewardCoins}";
            }
        }

        private void HandleClick()
        {
            if (boundOrder != null)
            {
                onClicked?.Invoke(boundOrder);
            }
        }
    }
}
