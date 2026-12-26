using System.Collections.Generic;
using LittleChefRestaurant.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Popup shop showing ONLY the 3 Version 1.0 upgrades (OVERRIDE 3):
    /// Better Stove, More Tables, and Better Counter. Zero oven/fridge, zero gems!
    /// </summary>
    public class UpgradeShopUI : MonoBehaviour
    {
        [System.Serializable]
        public class UpgradeCardRefs
        {
            public UpgradeData data;
            public Text titleText;
            public Text levelText;
            public Text effectText;
            public Button buyButton;
            public Text buyButtonText;
            public Image buyButtonImage;
        }

        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button closeButton;
        [SerializeField] private List<UpgradeCardRefs> cards = new List<UpgradeCardRefs>();

        private bool listenersBound;
        private bool isOpen;

        private static readonly Color AffordColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color BlockedColor = new Color(0.68f, 0.70f, 0.72f, 1f);
        private static readonly Color MaxedColor = new Color(0.95f, 0.72f, 0.20f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (closeButton != null) closeButton.onClick.AddListener(Hide);
            for (int i = 0; i < cards.Count; i++)
            {
                int idx = i;
                if (cards[i] != null && cards[i].buyButton != null)
                {
                    cards[i].buyButton.onClick.AddListener(() => HandleBuyClicked(idx));
                }
            }
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            if (feedbackText != null) feedbackText.text = "Spend Gold Coins to upgrade your kitchen!";
            RefreshCards();
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void RefreshCards()
        {
            int coins = economyManager != null ? economyManager.Coins : 0;
            if (coinsText != null) coinsText.text = $"Gold Coins: {coins}";

            if (upgradeManager == null) return;

            for (int i = 0; i < cards.Count; i++)
            {
                UpgradeCardRefs c = cards[i];
                if (c == null || c.data == null) continue;

                int lv = upgradeManager.GetCurrentLevel(c.data.upgradeType);
                int price = upgradeManager.GetNextPrice(c.data);
                bool maxed = lv >= c.data.maxLevel || price < 0;
                bool canAfford = !maxed && coins >= price;

                if (c.titleText != null) c.titleText.text = c.data.displayName;
                if (c.levelText != null) c.levelText.text = $"Level {lv} / {c.data.maxLevel}";
                if (c.effectText != null)
                {
                    if (maxed)
                    {
                        c.effectText.text = "Fully Upgraded!";
                    }
                    else if (c.data.levelEffectDescriptions != null && lv < c.data.levelEffectDescriptions.Length)
                    {
                        c.effectText.text = $"Next: {c.data.levelEffectDescriptions[lv]}";
                    }
                }

                if (c.buyButtonText != null)
                {
                    c.buyButtonText.text = maxed ? "MAXED ★" : $"BUY ({price})";
                }

                if (c.buyButtonImage != null)
                {
                    c.buyButtonImage.color = maxed ? MaxedColor : (canAfford ? AffordColor : BlockedColor);
                }

                if (c.buyButton != null)
                {
                    c.buyButton.interactable = !maxed;
                }
            }
        }

        private void HandleBuyClicked(int index)
        {
            if (upgradeManager == null || index < 0 || index >= cards.Count) return;
            UpgradeData data = cards[index].data;
            bool ok = upgradeManager.TryPurchaseUpgrade(data, out string msg);
            if (feedbackText != null)
            {
                feedbackText.text = msg;
                feedbackText.color = ok ? new Color(0.14f, 0.52f, 0.22f, 1f) : new Color(0.76f, 0.34f, 0.08f, 1f);
            }
            RefreshCards();
        }
    }
}
