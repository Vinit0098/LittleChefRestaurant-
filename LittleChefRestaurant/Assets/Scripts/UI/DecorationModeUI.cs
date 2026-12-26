using System.Collections.Generic;
using LittleChefRestaurant.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Compact bottom drawer for Decoration Mode so the Restaurant scene stays fully visible
    /// live above it while previewing decorations. Supports safe Confirm or Cancel (0 coins)!
    /// </summary>
    public class DecorationModeUI : MonoBehaviour
    {
        [System.Serializable]
        public class DecorOptionRefs
        {
            public DecorationData data;
            public Button optionButton;
            public Image swatchImage;
            public Text labelText;
            public Text priceText;
        }

        [SerializeField] private DecorationManager decorationManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Text confirmButtonText;
        [SerializeField] private Image confirmButtonImage;
        [SerializeField] private Button cancelButton;
        [SerializeField] private List<DecorOptionRefs> options = new List<DecorOptionRefs>();

        private bool listenersBound;
        private bool isOpen;

        private static readonly Color AffordColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color BlockedColor = new Color(0.68f, 0.70f, 0.72f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) HideWithoutCancel();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (confirmButton != null) confirmButton.onClick.AddListener(HandleConfirmClicked);
            if (cancelButton != null) cancelButton.onClick.AddListener(HandleCancelClicked);

            for (int i = 0; i < options.Count; i++)
            {
                int idx = i;
                if (options[i] != null && options[i].optionButton != null)
                {
                    options[i].optionButton.onClick.AddListener(() => HandleOptionClicked(idx));
                }
            }
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            if (decorationManager != null) decorationManager.EnterPreviewMode();
            if (statusText != null) statusText.text = "Tap any style to PREVIEW live! Nothing spent until Confirm.";
            RefreshUI();
        }

        public void HideWithoutCancel()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void HandleOptionClicked(int index)
        {
            if (decorationManager == null || index < 0 || index >= options.Count) return;
            DecorationData d = options[index].data;
            if (d == null) return;

            decorationManager.PreviewDecoration(d);
            if (statusText != null)
            {
                string ownedNote = decorationManager.IsOwned(d) ? "Owned!" : $"{d.coinPrice} Coins";
                statusText.text = $"Previewing: {d.displayName} ({ownedNote})";
            }
            RefreshUI();
        }

        private void HandleConfirmClicked()
        {
            if (decorationManager == null) return;
            bool ok = decorationManager.TryConfirmPreview(out string msg);
            if (statusText != null) statusText.text = msg;

            if (ok)
            {
                HideWithoutCancel();
            }
            else
            {
                RefreshUI();
            }
        }

        private void HandleCancelClicked()
        {
            if (decorationManager != null) decorationManager.CancelPreview();
            HideWithoutCancel();
        }

        private void RefreshUI()
        {
            int coins = economyManager != null ? economyManager.Coins : 0;
            int pendingCost = decorationManager != null ? decorationManager.GetPendingCost() : 0;

            if (coinsText != null) coinsText.text = $"Coins: {coins}";

            if (confirmButtonText != null)
            {
                confirmButtonText.text = pendingCost > 0 ? $"CONFIRM ({pendingCost})" : "CONFIRM (FREE)";
            }

            if (confirmButtonImage != null)
            {
                confirmButtonImage.color = coins >= pendingCost ? AffordColor : BlockedColor;
            }

            if (decorationManager == null) return;
            for (int i = 0; i < options.Count; i++)
            {
                DecorOptionRefs o = options[i];
                if (o == null || o.data == null) continue;
                bool owned = decorationManager.IsOwned(o.data);
                bool selected = decorationManager.IsSelectedInPreview(o.data);

                if (o.labelText != null) o.labelText.text = selected ? $"✓ {o.data.displayName}" : o.data.displayName;
                if (o.priceText != null) o.priceText.text = owned ? "Owned" : $"{o.data.coinPrice}";
                if (o.swatchImage != null) o.swatchImage.color = o.data.tintColor;
            }
        }
    }
}
