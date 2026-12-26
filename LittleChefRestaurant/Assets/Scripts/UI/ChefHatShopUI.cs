using System;
using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Tabbed Chef Wardrobe screen — buy fun Hats AND epic Outfits with Gold Coins ONLY
    /// and mix-and-match 25 looks live in both the Kitchen and Main Menu!
    /// </summary>
    public class ChefHatShopUI : MonoBehaviour
    {
        [Serializable]
        public class HatCardView
        {
            public ChefHatData data;
            public Image bgImage;
            public Image previewImage;
            public Text nameText;
            public Text descText;
            public Button actionButton;
            public Image actionButtonImage;
            public Text actionButtonText;
        }

        [Serializable]
        public class OutfitCardView
        {
            public ChefOutfitData data;
            public Image bgImage;
            public Image previewImage;
            public Text nameText;
            public Text descText;
            public Button actionButton;
            public Image actionButtonImage;
            public Text actionButtonText;
        }

        [SerializeField] private ChefHatManager hatManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private GameObject panelRoot;

        [Header("3-Layer Live Chef Preview")]
        [SerializeField] private Image heroOutfitImage;
        [SerializeField] private Image heroFaceImage;
        [SerializeField] private Image heroHatOverlayImage;
        [SerializeField] private Text heroNameText;

        [Header("Tabs")]
        [SerializeField] private Button hatsTabButton;
        [SerializeField] private Image hatsTabImage;
        [SerializeField] private Button outfitsTabButton;
        [SerializeField] private Image outfitsTabImage;
        [SerializeField] private GameObject hatsListRoot;
        [SerializeField] private GameObject outfitsListRoot;

        [Header("Common")]
        [SerializeField] private Text coinsText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button closeButton;
        [SerializeField] private List<HatCardView> cards = new List<HatCardView>();
        [SerializeField] private List<OutfitCardView> outfitCards = new List<OutfitCardView>();

        private bool listenersBound;
        private bool isOpen;
        private bool showingOutfits;

        private static readonly Color CardNormal = new Color(1f, 0.97f, 0.90f, 1f);
        private static readonly Color CardWearing = new Color(1f, 0.91f, 0.62f, 1f);
        private static readonly Color BuyColor = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color EquipColor = new Color(0.26f, 0.60f, 0.86f, 1f);
        private static readonly Color WearingColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color LockedColor = new Color(0.68f, 0.70f, 0.72f, 1f);
        private static readonly Color TabActiveHat = new Color(0.93f, 0.36f, 0.54f, 1f);
        private static readonly Color TabActiveOutfit = new Color(0.42f, 0.32f, 0.78f, 1f);
        private static readonly Color TabInactive = new Color(0.84f, 0.80f, 0.74f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void OnEnable()
        {
            GameEvents.OnCoinsChanged += HandleCoinsChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnCoinsChanged -= HandleCoinsChanged;
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (closeButton != null) closeButton.onClick.AddListener(Hide);
            if (hatsTabButton != null) hatsTabButton.onClick.AddListener(() => SwitchTab(false));
            if (outfitsTabButton != null) outfitsTabButton.onClick.AddListener(() => SwitchTab(true));

            for (int i = 0; i < cards.Count; i++)
            {
                ChefHatData captured = cards[i].data;
                if (cards[i].actionButton != null && captured != null)
                    cards[i].actionButton.onClick.AddListener(() => HandleHatClicked(captured));
            }

            for (int i = 0; i < outfitCards.Count; i++)
            {
                ChefOutfitData captured = outfitCards[i].data;
                if (outfitCards[i].actionButton != null && captured != null)
                    outfitCards[i].actionButton.onClick.AddListener(() => HandleOutfitClicked(captured));
            }
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            if (feedbackText != null) feedbackText.text = "Mix & match Hats + Outfits with Gold Coins!";
            SwitchTab(showingOutfits);
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void SwitchTab(bool showOutfits)
        {
            showingOutfits = showOutfits;
            if (hatsListRoot != null) hatsListRoot.SetActive(!showOutfits);
            if (outfitsListRoot != null) outfitsListRoot.SetActive(showOutfits);
            if (hatsTabImage != null) hatsTabImage.color = !showOutfits ? TabActiveHat : TabInactive;
            if (outfitsTabImage != null) outfitsTabImage.color = showOutfits ? TabActiveOutfit : TabInactive;
            RefreshUI();
        }

        private void HandleCoinsChanged(int newBalance)
        {
            if (isOpen) RefreshUI();
        }

        private void HandleHatClicked(ChefHatData hat)
        {
            if (hatManager == null) return;
            hatManager.TryBuyOrEquip(hat, out string msg);
            if (feedbackText != null) feedbackText.text = msg;
            RefreshUI();
        }

        private void HandleOutfitClicked(ChefOutfitData outfit)
        {
            if (hatManager == null) return;
            hatManager.TryBuyOrEquipOutfit(outfit, out string msg);
            if (feedbackText != null) feedbackText.text = msg;
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (hatManager == null) return;

            int coins = economyManager != null ? economyManager.Coins : 0;
            if (coinsText != null) coinsText.text = $"{coins} Coins";

            ChefHatData eqHat = hatManager.GetEquippedHatData();
            ChefOutfitData eqOutfit = hatManager.GetEquippedOutfitData();

            if (heroOutfitImage != null && eqOutfit != null && eqOutfit.outfitLayerSprite != null)
            {
                heroOutfitImage.sprite = eqOutfit.outfitLayerSprite;
                heroOutfitImage.preserveAspect = true;
                heroOutfitImage.enabled = true;
            }
            if (heroHatOverlayImage != null && eqHat != null && eqHat.hatOverlaySprite != null)
            {
                heroHatOverlayImage.sprite = eqHat.hatOverlaySprite;
                heroHatOverlayImage.preserveAspect = true;
                heroHatOverlayImage.enabled = true;
            }
            if (heroNameText != null)
            {
                string hName = eqHat != null ? eqHat.displayName : "Classic Toque";
                string oName = eqOutfit != null ? eqOutfit.displayName : "Classic Coat";
                heroNameText.text = $"{hName}  +  {oName}";
            }

            // Refresh Hats tab
            for (int i = 0; i < cards.Count; i++)
            {
                HatCardView v = cards[i];
                if (v == null || v.data == null) continue;
                ApplyCardState(v.data.displayName, v.data.description, v.data.chefSprite, v.data.coinCost,
                    hatManager.IsOwned(v.data), hatManager.IsEquipped(v.data), coins,
                    v.bgImage, v.previewImage, v.nameText, v.descText, v.actionButton, v.actionButtonImage, v.actionButtonText);
            }

            // Refresh Outfits tab
            for (int i = 0; i < outfitCards.Count; i++)
            {
                OutfitCardView v = outfitCards[i];
                if (v == null || v.data == null) continue;
                ApplyCardState(v.data.displayName, v.data.description, v.data.previewChefSprite, v.data.coinCost,
                    hatManager.IsOutfitOwned(v.data), hatManager.IsOutfitEquipped(v.data), coins,
                    v.bgImage, v.previewImage, v.nameText, v.descText, v.actionButton, v.actionButtonImage, v.actionButtonText);
            }
        }

        private static void ApplyCardState(string title, string desc, Sprite preview, int cost,
            bool owned, bool wearing, int coins,
            Image bg, Image icon, Text nameTxt, Text descTxt, Button btn, Image btnImg, Text btnTxt)
        {
            bool canAfford = coins >= cost;
            if (bg != null) bg.color = wearing ? CardWearing : CardNormal;
            if (icon != null && preview != null) { icon.sprite = preview; icon.preserveAspect = true; }
            if (nameTxt != null) nameTxt.text = title;
            if (descTxt != null) descTxt.text = desc;

            if (wearing)
            {
                if (btnTxt != null) btnTxt.text = "WEARING";
                if (btnImg != null) btnImg.color = WearingColor;
                if (btn != null) btn.interactable = false;
            }
            else if (owned)
            {
                if (btnTxt != null) btnTxt.text = "WEAR";
                if (btnImg != null) btnImg.color = EquipColor;
                if (btn != null) btn.interactable = true;
            }
            else
            {
                if (btnTxt != null) btnTxt.text = $"{cost} Coins";
                if (btnImg != null) btnImg.color = canAfford ? BuyColor : LockedColor;
                if (btn != null) btn.interactable = true;
            }
        }
    }
}
