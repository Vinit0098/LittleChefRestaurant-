using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Soft pulsing golden spotlight behind each real kitchen zone (Grill, Deep Fryer, Drinks, Prep Plate)
    /// so kids immediately see which real machine is needed next without switching tabs!
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class KitchenZoneHighlighter : MonoBehaviour
    {
        [SerializeField] private StationType zoneType = StationType.Stove;
        [SerializeField] private Color activeGlowColor = new Color(1f, 0.86f, 0.28f, 0.52f);
        [SerializeField] private Color idleColor = new Color(1f, 0.86f, 0.28f, 0f);

        private Image glowImage;
        private bool isHighlighted;

        private void Awake()
        {
            glowImage = GetComponent<Image>();
            glowImage.raycastTarget = false;
            glowImage.color = idleColor;
        }

        private void OnEnable()
        {
            GameEvents.OnSuggestedStationChanged += HandleSuggestedChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnSuggestedStationChanged -= HandleSuggestedChanged;
        }

        private void HandleSuggestedChanged(StationType suggested)
        {
            isHighlighted = (suggested == zoneType);
            if (!isHighlighted && glowImage != null)
            {
                glowImage.color = idleColor;
            }
        }

        private void Update()
        {
            if (!isHighlighted || glowImage == null) return;

            bool reduce = SaveManager.Instance != null &&
                          SaveManager.Instance.Data != null &&
                          SaveManager.Instance.Data.reducedMotion;
            if (reduce)
            {
                glowImage.color = activeGlowColor;
                return;
            }

            float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 4.8f);
            Color c = activeGlowColor;
            c.a = activeGlowColor.a * pulse;
            glowImage.color = c;
        }
    }
}
