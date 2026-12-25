using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Visually stacks added ingredients onto the prep/assembly plate with snap/bounce animation.
    /// </summary>
    public class AssemblyPlate : MonoBehaviour
    {
        [SerializeField] private RectTransform layerContainer;
        [SerializeField] private GameObject layerPrefab;
        [SerializeField] private float baseStartY = -28f;
        [SerializeField] private Vector2 layerSize = new Vector2(280f, 130f);

        private readonly List<GameObject> spawnedLayers = new List<GameObject>();
        private float currentStackHeight;

        public void AddLayer(IngredientData ingredient, int stepIndex)
        {
            if (ingredient == null || layerContainer == null)
            {
                return;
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
            rt.sizeDelta = layerSize;

            float targetY = baseStartY + currentStackHeight;
            currentStackHeight += ingredient.stackHeightOffset;
            layerObj.transform.SetAsLastSibling();

            spawnedLayers.Add(layerObj);
            StartCoroutine(BounceInRoutine(rt, new Vector2(0f, targetY)));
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

        private IEnumerator BounceInRoutine(RectTransform target, Vector2 targetPos)
        {
            if (target == null)
            {
                yield break;
            }

            Vector2 startPos = targetPos + new Vector2(0f, 110f);
            float elapsed = 0f;
            const float dropDuration = 0.18f;

            while (elapsed < dropDuration)
            {
                if (target == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dropDuration);
                float eased = 1f - (1f - t) * (1f - t);
                target.anchoredPosition = Vector2.Lerp(startPos, targetPos, eased);
                float scale = Mathf.Lerp(0.85f, 1.08f, t);
                target.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            elapsed = 0f;
            const float settleDuration = 0.12f;
            while (elapsed < settleDuration)
            {
                if (target == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / settleDuration);
                float scale = Mathf.Lerp(1.08f, 1f, t);
                target.anchoredPosition = targetPos;
                target.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            if (target != null)
            {
                target.anchoredPosition = targetPos;
                target.localScale = Vector3.one;
            }
        }
    }
}
