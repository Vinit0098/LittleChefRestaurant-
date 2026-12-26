using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Cozy, non-blocking visual step guide displayed during Level 1's first Burger.
    /// Automatically hides once the player serves their first order!
    /// </summary>
    public class TutorialOverlayUI : MonoBehaviour
    {
        [SerializeField] private GameObject bannerRoot;
        [SerializeField] private Text tutorialText;

        private bool tutorialActive;

        private void OnEnable()
        {
            GameEvents.OnPlateProgressChanged += HandlePlateProgress;
            GameEvents.OnOrderServed += HandleOrderServed;
        }

        private void OnDisable()
        {
            GameEvents.OnPlateProgressChanged -= HandlePlateProgress;
            GameEvents.OnOrderServed -= HandleOrderServed;
        }

        public void SetTutorialActive(bool active)
        {
            tutorialActive = active;
            if (bannerRoot != null)
            {
                bannerRoot.SetActive(active);
            }

            if (active)
            {
                UpdateStepText(0);
            }
        }

        private void HandlePlateProgress(int current, int required)
        {
            if (!tutorialActive) return;
            UpdateStepText(current);
        }

        private void HandleOrderServed(ActiveOrder order, int coins)
        {
            if (!tutorialActive) return;
            SetTutorialActive(false);
        }

        private void UpdateStepText(int stepIndex)
        {
            if (tutorialText == null) return;

            tutorialText.text = stepIndex switch
            {
                0 => "Tutorial 1/6: Tap Bottom Bun!",
                1 => "Tutorial 2/6: Tap Lettuce!",
                2 => "Tutorial 3/6: Tap Tomato!",
                3 => "Tutorial 4/6: Tap Stove → Cook & FLIP Patty → Tap Cooked Patty!",
                4 => "Tutorial 5/6: Tap Top Bun!",
                _ => "Tutorial 6/6: Awesome! Tap SERVE! to earn coins!"
            };
        }
    }
}
