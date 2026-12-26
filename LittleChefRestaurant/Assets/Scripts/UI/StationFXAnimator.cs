using System.Collections;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Adds lively rising oil bubbles (Fryer), warm sizzle steam (Stove),
    /// and sparkle pops (Drinks/Ready) right inside each station card!
    /// Respects SaveData.reducedMotion cleanly.
    /// </summary>
    public class StationFXAnimator : MonoBehaviour
    {
        [SerializeField] private StationController station;
        [SerializeField] private RectTransform fxContainer;
        [SerializeField] private Sprite bubbleSprite;
        [SerializeField] private Sprite steamSprite;
        [SerializeField] private Sprite sparkleSprite;
        [SerializeField] private StationController.StationMode mode = StationController.StationMode.FryerBubble;

        private float spawnTimer;
        private bool wasReady;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void Update()
        {
            if (station == null || fxContainer == null || IsReducedMotion) return;

            bool ready = station.IsReady;
            if (ready && !wasReady)
            {
                SpawnReadySparkles();
            }
            wasReady = ready;

            if (!station.IsCooking) return;

            spawnTimer -= Time.unscaledDeltaTime;
            if (spawnTimer > 0f) return;

            if (mode == StationController.StationMode.FryerBubble)
            {
                spawnTimer = 0.16f;
                SpawnRisingParticle(bubbleSprite != null ? bubbleSprite : steamSprite,
                    new Color(1f, 0.88f, 0.34f, 0.90f),
                    Random.Range(-110f, 110f), -20f, Random.Range(22f, 36f), Random.Range(0.55f, 0.85f));
            }
            else if (mode == StationController.StationMode.GrillFlip)
            {
                spawnTimer = 0.24f;
                SpawnRisingParticle(steamSprite,
                    new Color(1f, 0.96f, 0.90f, 0.72f),
                    Random.Range(-95f, 95f), 5f, Random.Range(42f, 62f), Random.Range(0.75f, 1.1f));
            }
            else
            {
                spawnTimer = 0.22f;
                SpawnRisingParticle(sparkleSprite != null ? sparkleSprite : bubbleSprite,
                    new Color(1f, 0.95f, 0.48f, 0.92f),
                    Random.Range(-70f, 70f), 10f, Random.Range(20f, 32f), 0.55f);
            }
        }

        private void SpawnReadySparkles()
        {
            if (sparkleSprite == null) return;
            for (int i = 0; i < 6; i++)
            {
                float angle = (i / 6f) * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(95f, 145f);
                StartCoroutine(BurstRoutine(sparkleSprite, new Vector2(0f, 35f), dir, 0.55f, 34f));
            }
        }

        private void SpawnRisingParticle(Sprite spr, Color col, float startX, float startY, float size, float duration)
        {
            if (spr == null) return;
            StartCoroutine(RiseRoutine(spr, col, new Vector2(startX, startY), size, duration));
        }

        private IEnumerator RiseRoutine(Sprite spr, Color col, Vector2 start, float size, float duration)
        {
            GameObject go = new GameObject("StationFX", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(fxContainer, false);
            Image img = go.GetComponent<Image>();
            img.sprite = spr;
            img.color = col;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = start;

            float driftX = Random.Range(-22f, 22f);
            float riseY = Random.Range(95f, 155f);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                if (go == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                rt.anchoredPosition = start + new Vector2(driftX * t + Mathf.Sin(t * 8f) * 6f, riseY * t);
                float s = Mathf.Lerp(0.5f, 1.15f, t < 0.35f ? t / 0.35f : 1f);
                rt.localScale = new Vector3(s, s, 1f);
                Color c = col;
                c.a = col.a * (1f - t * t);
                img.color = c;
                yield return null;
            }

            if (go != null) Destroy(go);
        }

        private IEnumerator BurstRoutine(Sprite spr, Vector2 start, Vector2 offset, float duration, float size)
        {
            GameObject go = new GameObject("ReadySparkle", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(fxContainer, false);
            Image img = go.GetComponent<Image>();
            img.sprite = spr;
            img.color = Color.white;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = start;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (go == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float ease = 1f - (1f - t) * (1f - t);
                rt.anchoredPosition = start + offset * ease;
                float s = Mathf.Lerp(1.1f, 0.25f, t);
                rt.localScale = new Vector3(s, s, 1f);
                rt.localRotation = Quaternion.Euler(0f, 0f, t * 140f);
                Color c = Color.white;
                c.a = 1f - t;
                img.color = c;
                yield return null;
            }

            if (go != null) Destroy(go);
        }
    }
}
