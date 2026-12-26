using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Soft joyful breathing pulse on the green SERVE! button whenever the active dish is complete!
    /// Respects SaveData.reducedMotion cleanly.
    /// </summary>
    public class ServeButtonPulse : MonoBehaviour
    {
        [SerializeField] private CookingManager cookingManager;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void Update()
        {
            bool ready = cookingManager != null && cookingManager.IsRecipeComplete;
            if (!ready || IsReducedMotion)
            {
                transform.localScale = Vector3.one;
                return;
            }

            float s = 1f + 0.048f * Mathf.Sin(Time.unscaledTime * 6.0f);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
