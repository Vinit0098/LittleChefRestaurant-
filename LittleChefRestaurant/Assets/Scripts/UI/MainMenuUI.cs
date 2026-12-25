using LittleChefRestaurant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Simple Main Menu controller for the Phase 1 vertical slice.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private RectTransform logoRect;

        private Vector2 logoBasePos;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            if (logoRect != null)
            {
                logoBasePos = logoRect.anchoredPosition;
            }

            if (playButton != null)
            {
                playButton.onClick.AddListener(HandlePlayClicked);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(HandlePlayClicked);
            }
        }

        private void Update()
        {
            if (logoRect == null)
            {
                return;
            }

            float floatY = Mathf.Sin(Time.unscaledTime * 1.8f) * 10f;
            logoRect.anchoredPosition = logoBasePos + new Vector2(0f, floatY);
        }

        public void HandlePlayClicked()
        {
            SceneLoader.LoadRestaurant();
        }
    }
}
