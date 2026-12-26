using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Clean 3-line Quick Menu drawer grouping Shop (with storefront icon) and
    /// Decor (with palette icon) so the Restaurant screen stays uncluttered.
    /// </summary>
    public class QuickMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button decorButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private UpgradeShopUI upgradeShopUI;
        [SerializeField] private DecorationModeUI decorationModeUI;
        [SerializeField] private SettingsUI settingsUI;

        private bool listenersBound;
        private bool isOpen;

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (shopButton != null) shopButton.onClick.AddListener(HandleShopClicked);
            if (decorButton != null) decorButton.onClick.AddListener(HandleDecorClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(HandleSettingsClicked);
            if (closeButton != null) closeButton.onClick.AddListener(Hide);
        }

        public void Toggle()
        {
            if (isOpen && panelRoot != null && panelRoot.activeSelf) Hide();
            else Open();
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void HandleShopClicked()
        {
            Hide();
            if (upgradeShopUI != null) upgradeShopUI.Open();
        }

        private void HandleDecorClicked()
        {
            Hide();
            if (decorationModeUI != null) decorationModeUI.Open();
        }

        private void HandleSettingsClicked()
        {
            Hide();
            if (settingsUI != null) settingsUI.Open();
        }
    }
}
