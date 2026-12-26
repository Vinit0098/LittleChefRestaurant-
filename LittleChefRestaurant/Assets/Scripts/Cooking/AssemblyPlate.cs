using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Visually stacks added ingredients onto the prep/assembly plate with snap/bounce animation.
    /// Supports smooth in-place replacement for container dishes like Lemonade (zero overlapping cups!).
    /// </summary>
    public class AssemblyPlate : MonoBehaviour
    {
        [SerializeField] private RectTransform layerContainer;
        [SerializeField] private GameObject layerPrefab;
        [SerializeField] private float baseStartY = 16f;
        [SerializeField] private Vector2 layerSize = new Vector2(280f, 130f);

        private readonly List<GameObject> spawnedLayers = new List<GameObject>();
        private float currentStackHeight;

        public void AddLayer(IngredientData ingredient, int stepIndex)
        {
            if (ingredient == null || layerContainer == null)
            {
                return;
            }

            Vector2 size = ingredient.customLayerSize != Vector2.zero ? ingredient.customLayerSize : layerSize;
            Vector2 targetPos = new Vector2(
                0f,
                ingredient.replacesPreviousLayers
                    ? baseStartY + ingredient.customYOffset
                    : baseStartY + currentStackHeight + ingredient.customYOffset
            );

            // Smooth in-place cup upgrade (Cup -> Cup w/ Lemon & Ice -> Full Lemonade)!
            if (ingredient.replacesPreviousLayers && spawnedLayers.Count > 0)
            {
                GameObject existing = spawnedLayers[spawnedLayers.Count - 1];
                if (existing != null)
                {
                    existing.name = $"Layer_{stepIndex}_{ingredient.ingredientId}";
                    Image exImg = existing.GetComponent<Image>();
                    if (exImg != null)
                    {
                        exImg.sprite = ingredient.assemblySprite != null ? ingredient.assemblySprite : ingredient.trayIconSprite;
                        exImg.color = exImg.sprite != null ? Color.white : ingredient.fallbackTint;
                        exImg.preserveAspect = true;
                        exImg.raycastTarget = false;
                    }

                    RectTransform exRt = existing.GetComponent<RectTransform>();
                    exRt.sizeDelta = size;
                    exRt.anchoredPosition = targetPos;
                    existing.transform.SetAsLastSibling();
                    StartCoroutine(InPlacePopRoutine(exRt, targetPos));
                    return;
                }
            }

            GameObject layerObj;
            if (layerPrefab != null)
            {
                layerObj = Instantiate(layerPrefab, layerContainer);
            }
            else
            {
                layerObj = new GameObject($"Layer_{ingredient.ingredientId}", typeof(RectTransform), typeof(Image));
                layerObj.transform.SetParent(layerContainer, false);
            }

            layerObj.name = $"Layer_{stepIndex}_{ingredient.ingredientId}";
            Image img = layerObj.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = ingredient.assemblySprite != null ? ingredient.assemblySprite : ingredient.trayIconSprite;
                img.color = img.sprite != null ? Color.white : ingredient.fallbackTint;
                img.preserveAspect = true;
                img.raycastTarget = false;
            }

            RectTransform rt = layerObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;

            if (!ingredient.replacesPreviousLayers)
            {
                currentStackHeight += ingredient.stackHeightOffset;
            }
            layerObj.transform.SetAsLastSibling();

            spawnedLayers.Add(layerObj);
            StartCoroutine(ingredient.replacesPreviousLayers
                ? InPlacePopRoutine(rt, targetPos)
                : BounceInRoutine(rt, targetPos));
        }

        public void ClearPlate()
        {
            StopAllCoroutines();
            for (int i = 0; i < spawnedLayers.Count; i++)
            {
                if (spawnedLayers[i] != null)
                {
                    Destroy(spawnedLayers[i]);
                }
            }

            spawnedLayers.Clear();
            currentStackHeight = 0f;
        }

        private IEnumerator InPlacePopRoutine(RectTransform target, Vector2 targetPos)
        {
            if (target == null) yield break;
            target.anchoredPosition = targetPos;

            float elapsed = 0f;
            const float duration = 0.24f;
            while (elapsed < duration)
            {
                if (target == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                // Smooth squash-and-stretch elastic settle
                float s;
                if (t < 0.45f)
                {
                    s = Mathf.Lerp(0.88f, 1.12f, t / 0.45f);
                }
                else
                {
                    s = Mathf.Lerp(1.12f, 1f, (t - 0.45f) / 0.55f);
                }

                float sx = 1f + (s - 1f) * 0.7f;
                target.localScale = new Vector3(sx, s, 1f);
                yield return null;
            }

            if (target != null)
            {
                target.localScale = Vector3.one;
                target.anchoredPosition = targetPos;
            }
        }

        private IEnumerator BounceInRoutine(RectTransform target, Vector2 targetPos)
        {
            if (target == null)
            {
                yield break;
            }

            Vector2 startPos = targetPos + new Vector2(0f, 130f);
            float startTilt = Random.Range(-10f, 10f);
            float elapsed = 0f;
            const float dropDuration = 0.17f;

            while (elapsed < dropDuration)
            {
                if (target == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dropDuration);
                float eased = t * t; // Snappy gravity fall!
                target.anchoredPosition = Vector2.Lerp(startPos, targetPos, eased);
                target.localScale = new Vector3(Mathf.Lerp(0.82f, 0.96f, t), Mathf.Lerp(1.12f, 1.04f, t), 1f);
                target.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startTilt, 0f, eased));
                yield return null;
            }

            // Juicy squash on landing -> elastic spring settle!
            elapsed = 0f;
            const float settleDuration = 0.20f;
            while (elapsed < settleDuration)
            {
                if (target == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / settleDuration);
                float sx, sy;
                if (t < 0.35f)
                {
                    float k = t / 0.35f;
                    sx = Mathf.Lerp(1.16f, 0.95f, k);
                    sy = Mathf.Lerp(0.82f, 1.07f, k);
                }
                else
                {
                    float k = (t - 0.35f) / 0.65f;
                    sx = Mathf.Lerp(0.95f, 1f, k);
                    sy = Mathf.Lerp(1.07f, 1f, k);
                }
                target.anchoredPosition = targetPos;
                target.localScale = new Vector3(sx, sy, 1f);
                target.localRotation = Quaternion.identity;
                yield return null;
            }

            if (target != null)
            {
                target.anchoredPosition = targetPos;
                target.localScale = Vector3.one;
                target.localRotation = Quaternion.identity;
            }
        }
    }
}
