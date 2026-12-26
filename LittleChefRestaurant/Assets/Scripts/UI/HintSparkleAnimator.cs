using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Subtle twinkling rotation & scale pulse for golden sparkle icons beside the Hint banner.
    /// Respects SaveData.reducedMotion cleanly.
    /// </summary>
    public class HintSparkleAnimator : MonoBehaviour
    {
        [SerializeField] private float phaseOffset;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void Update()
        {
            if (IsReducedMotion)
            {
                transform.localScale = Vector3.one;
                transform.localRotation = Quaternion.identity;
                return;
            }

            float t = Time.unscaledTime * 3.4f + phaseOffset;
            float s = 0.85f + 0.25f * Mathf.Abs(Mathf.Sin(t));
            float z = Mathf.Sin(t * 0.7f) * 18f;
            transform.localScale = new Vector3(s, s, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, z);
        }
    }
}
