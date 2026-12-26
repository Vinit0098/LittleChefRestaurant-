using System.Collections;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Brings the Kitchen Chef Avatar to life with gentle breathing idle motion
    /// and a joyful hop/wiggle whenever you add an ingredient or serve an order!
    /// Respects SaveData.reducedMotion cleanly.
    /// </summary>
    public class KitchenChefAnimator : MonoBehaviour
    {
        private RectTransform rect;
        private Vector2 basePos;
        private Coroutine hopRoutine;
        private bool captured;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void Awake()
        {
            Capture();
        }

        private void OnEnable()
        {
            Capture();
            GameEvents.OnIngredientAdded += HandleIngredientAdded;
            GameEvents.OnOrderServed += HandleOrderServed;
        }

        private void OnDisable()
        {
            GameEvents.OnIngredientAdded -= HandleIngredientAdded;
            GameEvents.OnOrderServed -= HandleOrderServed;
        }

        private void Capture()
        {
            if (captured) return;
            rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                basePos = rect.anchoredPosition;
                captured = true;
            }
        }

        private void Update()
        {
            if (rect == null || hopRoutine != null) return;
            if (IsReducedMotion)
            {
                rect.anchoredPosition = basePos;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;
                return;
            }

            float t = Time.unscaledTime;
            float bob = Mathf.Sin(t * 2.8f) * 4.5f;
            float tilt = Mathf.Sin(t * 1.4f) * 2.2f;
            rect.anchoredPosition = basePos + new Vector2(0f, bob);
            rect.localRotation = Quaternion.Euler(0f, 0f, tilt);
        }

        private void HandleIngredientAdded(IngredientData ing)
        {
            TriggerHop(18f, 0.24f);
        }

        private void HandleOrderServed(ActiveOrder order, int coins)
        {
            TriggerHop(34f, 0.42f);
        }

        private void TriggerHop(float height, float duration)
        {
            if (IsReducedMotion || rect == null || !isActiveAndEnabled) return;
            if (hopRoutine != null) StopCoroutine(hopRoutine);
            hopRoutine = StartCoroutine(HopRoutine(height, duration));
        }

        private IEnumerator HopRoutine(float height, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float arc = Mathf.Sin(t * Mathf.PI);
                float squash = t < 0.15f
                    ? Mathf.Lerp(1f, 0.90f, t / 0.15f)
                    : (t > 0.85f ? Mathf.Lerp(0.92f, 1f, (t - 0.85f) / 0.15f) : 1.06f);
                float sx = 1f / Mathf.Sqrt(squash);

                rect.anchoredPosition = basePos + new Vector2(0f, arc * height);
                rect.localScale = new Vector3(sx, squash, 1f);
                rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * Mathf.PI * 2f) * 6f);
                yield return null;
            }

            rect.anchoredPosition = basePos;
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
            hopRoutine = null;
        }
    }
}
