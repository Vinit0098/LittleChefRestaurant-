using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Handles tap-to-add interaction and kid-friendly pop/wiggle feedback for an ingredient button.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class IngredientController : MonoBehaviour
    {
        [SerializeField] private IngredientData ingredientData;
        [SerializeField] private CookingManager cookingManager;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text labelText;

        private Button button;
        private RectTransform rectTransform;
        private RectTransform iconRect;
        private Vector2 iconBaseAnchoredPos;
        private Coroutine feedbackRoutine;

        public IngredientData IngredientData => ingredientData;

        private void Awake()
        {
            button = GetComponent<Button>();
            rectTransform = GetComponent<RectTransform>();
            if (iconImage != null)
            {
                iconRect = iconImage.rectTransform;
                iconBaseAnchoredPos = iconRect.anchoredPosition;
            }

            button.onClick.AddListener(HandleTap);
            ApplyVisuals();
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleTap);
            }
        }

        public void Configure(IngredientData data, CookingManager manager)
        {
            ingredientData = data;
            cookingManager = manager;
            gameObject.SetActive(data != null);
            ApplyVisuals();
        }

        public void SetReadyTint(bool needsPrepAndNotReady)
        {
            Image bg = GetComponent<Image>();
            if (bg != null)
            {
                bg.color = needsPrepAndNotReady
                    ? new Color(0.95f, 0.90f, 0.80f, 0.88f)
                    : new Color(1f, 0.98f, 0.93f, 1f);
            }
        }

        private void ApplyVisuals()
        {
            if (ingredientData == null)
            {
                return;
            }

            if (iconImage != null && ingredientData.trayIconSprite != null)
            {
                iconImage.sprite = ingredientData.trayIconSprite;
                iconImage.preserveAspect = true;
            }

            if (labelText != null)
            {
                labelText.text = ingredientData.displayName;
            }
        }

        private void HandleTap()
        {
            if (cookingManager == null || ingredientData == null)
            {
                return;
            }

            bool accepted = cookingManager.TryAddIngredient(ingredientData);
            if (feedbackRoutine != null)
            {
                StopCoroutine(feedbackRoutine);
                if (iconRect != null) iconRect.anchoredPosition = iconBaseAnchoredPos;
                rectTransform.localScale = Vector3.one;
            }

            feedbackRoutine = StartCoroutine(accepted ? PopRoutine() : GentleWiggleRoutine());
        }

        private IEnumerator PopRoutine()
        {
            float elapsed = 0f;
            const float duration = 0.22f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                float scale = t < 0.45f
                    ? Mathf.Lerp(1f, 1.14f, t / 0.45f)
                    : Mathf.Lerp(1.14f, 1f, (t - 0.45f) / 0.55f);
                rectTransform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            rectTransform.localScale = Vector3.one;
            feedbackRoutine = null;
        }

        private IEnumerator GentleWiggleRoutine()
        {
            // Wiggle the inner icon so GridLayoutGroup positions on the button are never disturbed.
            RectTransform target = iconRect != null ? iconRect : rectTransform;
            Vector2 restPos = iconRect != null ? iconBaseAnchoredPos : target.anchoredPosition;

            float elapsed = 0f;
            const float duration = 0.30f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                float offsetX = Mathf.Sin(t * Mathf.PI * 5f) * 14f * (1f - t);
                target.anchoredPosition = restPos + new Vector2(offsetX, 0f);
                yield return null;
            }

            target.anchoredPosition = restPos;
            feedbackRoutine = null;
        }
    }
}
