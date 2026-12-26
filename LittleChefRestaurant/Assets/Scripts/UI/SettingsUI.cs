using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Kid-friendly Settings panel with live Music/SFX toggles, accessibility options
    /// (Large Text, Reduced Motion), Parent Info link, and safe double-tap Reset Progress.
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button musicToggleBtn;
        [SerializeField] private Text musicToggleText;
        [SerializeField] private Image musicToggleBg;
        [SerializeField] private Button sfxToggleBtn;
        [SerializeField] private Text sfxToggleText;
        [SerializeField] private Image sfxToggleBg;
        [SerializeField] private Button largeTextToggleBtn;
        [SerializeField] private Text largeTextToggleLabel;
        [SerializeField] private Button reducedMotionToggleBtn;
        [SerializeField] private Text reducedMotionToggleLabel;
        [SerializeField] private Button parentInfoBtn;
        [SerializeField] private Button resetProgressBtn;
        [SerializeField] private Text resetProgressText;
        [SerializeField] private Button closeBtn;
        [SerializeField] private ParentInfoUI parentInfoUI;

        private bool listenersBound;
        private bool isOpen;
        private bool resetArmed;

        private static readonly Color OnColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color OffColor = new Color(0.66f, 0.68f, 0.70f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (musicToggleBtn != null) musicToggleBtn.onClick.AddListener(HandleToggleMusic);
            if (sfxToggleBtn != null) sfxToggleBtn.onClick.AddListener(HandleToggleSfx);
            if (largeTextToggleBtn != null) largeTextToggleBtn.onClick.AddListener(HandleToggleLargeText);
            if (reducedMotionToggleBtn != null) reducedMotionToggleBtn.onClick.AddListener(HandleToggleReducedMotion);
            if (parentInfoBtn != null) parentInfoBtn.onClick.AddListener(HandleParentInfoClicked);
            if (resetProgressBtn != null) resetProgressBtn.onClick.AddListener(HandleResetClicked);
            if (closeBtn != null) closeBtn.onClick.AddListener(Hide);
        }

        public void Open()
        {
            isOpen = true;
            resetArmed = false;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            RefreshUI();
        }

        public void Hide()
        {
            isOpen = false;
            resetArmed = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void HandleToggleMusic()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.ToggleMusic();
            else
            {
                var sm = SaveManager.EnsureInstance();
                sm.Data.musicEnabled = !sm.Data.musicEnabled;
                sm.Save();
            }
            RefreshUI();
        }

        private void HandleToggleSfx()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.ToggleSfx();
            else
            {
                var sm = SaveManager.EnsureInstance();
                sm.Data.sfxEnabled = !sm.Data.sfxEnabled;
                sm.Save();
            }
            RefreshUI();
        }

        private void HandleToggleLargeText()
        {
            var sm = SaveManager.EnsureInstance();
            sm.Data.largeTextEnabled = !sm.Data.largeTextEnabled;
            sm.Save();
            GameEvents.RaiseLargeTextChanged(sm.Data.largeTextEnabled);
            RefreshUI();
        }

        private void HandleToggleReducedMotion()
        {
            var sm = SaveManager.EnsureInstance();
            sm.Data.reducedMotion = !sm.Data.reducedMotion;
            sm.Save();
            RefreshUI();
        }

        private void HandleParentInfoClicked()
        {
            if (parentInfoUI != null) parentInfoUI.Open();
        }

        private void HandleResetClicked()
        {
            if (!resetArmed)
            {
                resetArmed = true;
                if (resetProgressText != null) resetProgressText.text = "Tap Again to Confirm Reset";
                if (resetProgressBtn != null && resetProgressBtn.image != null)
                    resetProgressBtn.image.color = new Color(0.88f, 0.22f, 0.22f, 1f);
                return;
            }

            SaveManager.EnsureInstance().ResetAllProgress();
            resetArmed = false;
            if (resetProgressText != null) resetProgressText.text = "Progress Reset!";
            SceneLoader.LoadMainMenu();
        }

        private void RefreshUI()
        {
            var d = SaveManager.EnsureInstance().Data;
            if (d == null) return;

            if (musicToggleText != null) musicToggleText.text = d.musicEnabled ? "Music: ON" : "Music: OFF";
            if (musicToggleBg != null) musicToggleBg.color = d.musicEnabled ? OnColor : OffColor;

            if (sfxToggleText != null) sfxToggleText.text = d.sfxEnabled ? "Sound SFX: ON" : "Sound SFX: OFF";
            if (sfxToggleBg != null) sfxToggleBg.color = d.sfxEnabled ? OnColor : OffColor;

            if (largeTextToggleLabel != null) largeTextToggleLabel.text = d.largeTextEnabled ? "Large Text: ON" : "Large Text: OFF";
            if (reducedMotionToggleLabel != null) reducedMotionToggleLabel.text = d.reducedMotion ? "Reduced Motion: ON" : "Reduced Motion: OFF";
            if (resetProgressText != null) resetProgressText.text = "Reset All Progress";
            if (resetProgressBtn != null && resetProgressBtn.image != null)
                resetProgressBtn.image.color = new Color(0.85f, 0.42f, 0.36f, 1f);
        }
    }
}
