using System.Collections;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Brass cafe service bell perched on the wooden counter!
    /// Bounces, rings, and flashes subtly whenever a new customer arrives or the player taps it.
    /// Respects SaveData.reducedMotion cleanly.
    /// </summary>
    public class ServiceBellAnimator : MonoBehaviour
    {
        private RectTransform rect;
        private Vector2 basePos;
        private Coroutine ringRoutine;
        private Button tapButton;
        private bool captured;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void Awake()
        {
            Capture();
            tapButton = GetComponent<Button>();
            if (tapButton != null)
            {
                tapButton.onClick.AddListener(HandleTapped);
            }
        }

        private void OnDestroy()
        {
            if (tapButton != null)
            {
                tapButton.onClick.RemoveListener(HandleTapped);
            }
        }

        private void OnEnable()
        {
            Capture();
            GameEvents.OnOrderCreated += HandleOrderCreated;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderCreated -= HandleOrderCreated;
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

        private void HandleOrderCreated(ActiveOrder order)
        {
            TriggerRing(playSound: false); // AudioManager already plays doorbell on OrderCreated
        }

        private void HandleTapped()
        {
            TriggerRing(playSound: true);
        }

        public void TriggerRing(bool playSound)
        {
            if (playSound && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDoorbell();
            }

            if (IsReducedMotion || rect == null || !isActiveAndEnabled) return;
            if (ringRoutine != null) StopCoroutine(ringRoutine);
            ringRoutine = StartCoroutine(RingRoutine());
        }

        private IEnumerator RingRoutine()
        {
            float elapsed = 0f;
            const float dur = 0.45f;
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float damp = 1f - t;
                float tilt = Mathf.Sin(t * Mathf.PI * 6f) * 14f * damp;
                float hop = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2f)) * 12f * damp;
                float scale = 1f + 0.14f * Mathf.Sin(t * Mathf.PI) * damp;

                rect.anchoredPosition = basePos + new Vector2(0f, hop);
                rect.localRotation = Quaternion.Euler(0f, 0f, tilt);
                rect.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            rect.anchoredPosition = basePos;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            ringRoutine = null;
        }
    }
}
