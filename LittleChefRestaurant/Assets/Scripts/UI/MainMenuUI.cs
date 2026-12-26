using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Main Menu controller supporting Play and Continue (loads saved offline progress).
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueButtonText;
        [SerializeField] private Text savedCoinsText;
        [SerializeField] private RectTransform logoRect;

        private Vector2 logoBasePos;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            if (logoRect != null)
            {
                logoBasePos = logoRect.anchoredPosition;
            }

            if (playButton != null) playButton.onClick.AddListener(HandlePlayClicked);
            if (continueButton != null) continueButton.onClick.AddListener(HandleContinueClicked);
        }

        private void Start()
        {
            RefreshSaveButtons();
        }

        private void OnDestroy()
        {
            if (playButton != null) playButton.onClick.RemoveListener(HandlePlayClicked);
            if (continueButton != null) continueButton.onClick.RemoveListener(HandleContinueClicked);
        }

        private void Update()
        {
            if (logoRect == null) return;
            bool reduce = SaveManager.Instance != null && SaveManager.Instance.Data != null && SaveManager.Instance.Data.reducedMotion;
            if (reduce)
            {
                logoRect.anchoredPosition = logoBasePos;
                return;
            }
            float floatY = Mathf.Sin(Time.unscaledTime * 1.8f) * 10f;
            logoRect.anchoredPosition = logoBasePos + new Vector2(0f, floatY);
        }

        public void RefreshSaveButtons()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            bool hasSave = sm != null && sm.HasSavedProgress();

            if (continueButton != null)
            {
                GameObject target = continueButton.transform.parent != null && continueButton.transform.parent.name.EndsWith("_Wrap")
                    ? continueButton.transform.parent.gameObject
                    : continueButton.gameObject;
                target.SetActive(hasSave);
            }

            if (hasSave && continueButtonText != null)
            {
                int lvl = sm.Data.currentLevelIndex + 1;
                continueButtonText.text = $"CONTINUE (Lv {lvl})";
            }

            if (savedCoinsText != null)
            {
                int coins = sm != null && sm.Data != null ? sm.Data.coins : 0;
                savedCoinsText.text = $"{coins} Coins";
                savedCoinsText.gameObject.SetActive(true);
            }
        }

        public void HandlePlayClicked()
        {
            SaveManager.EnsureInstance();
            SceneLoader.LoadRestaurant();
        }

        public void HandleContinueClicked()
        {
            SaveManager.EnsureInstance();
            SceneLoader.LoadRestaurant();
        }
    }
}
