using System.Collections;
using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Lightweight, kid-friendly UI "juice" controller:
    /// - Flying Gold Coins arcing into the top Coin Badge on serve
    /// - Floating hearts & golden sparkles on happy serves & achievements
    /// - Soft rising steam puffs when hot food lands on the plate
    /// Respects SaveData.reducedMotion cleanly!
    /// </summary>
    public class JuiceFXController : MonoBehaviour
    {
        [Header("FX Layer & Targets")]
        [SerializeField] private RectTransform fxLayer;
        [SerializeField] private RectTransform coinTargetRect;
        [SerializeField] private RectTransform plateOriginRect;

        [Header("FX Sprites")]
        [SerializeField] private Sprite coinSprite;
        [SerializeField] private Sprite heartSprite;
        [SerializeField] private Sprite sparkleSprite;
        [SerializeField] private Sprite steamSprite;

        private bool IsReducedMotion =>
            SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.reducedMotion;

        private void OnEnable()
        {
            GameEvents.OnOrderServed += HandleOrderServed;
            GameEvents.OnIngredientAdded += HandleIngredientAdded;
            GameEvents.OnAchievementUnlocked += HandleAchievementUnlocked;
            GameEvents.OnStationItemReady += HandleStationReady;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderServed -= HandleOrderServed;
            GameEvents.OnIngredientAdded -= HandleIngredientAdded;
            GameEvents.OnAchievementUnlocked -= HandleAchievementUnlocked;
            GameEvents.OnStationItemReady -= HandleStationReady;
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            if (IsReducedMotion || fxLayer == null) return;

            Vector2 origin = GetSeatOrigin(order != null ? order.seatIndex : 1);
            int coinCount = Mathf.Clamp(coinsAwarded / 6, 3, 7);
            SpawnCoinBurst(origin, coinCount);
            SpawnHeartStarBurst(origin + new Vector2(0f, 30f), 5);
        }

        private void HandleIngredientAdded(IngredientData ingredient)
        {
            if (IsReducedMotion || fxLayer == null || ingredient == null) return;
            if (ingredient.requiresCooking ||
                ingredient.ingredientId == "patty_cooked" ||
                ingredient.ingredientId == "sausage_cooked" ||
                ingredient.ingredientId == "fries_golden")
            {
                Vector2 origin = GetPlateLocalOrigin();
                SpawnSteamBurst(origin, 4);
            }
        }

        private void HandleAchievementUnlocked(AchievementData ach)
        {
            if (IsReducedMotion || fxLayer == null) return;
            SpawnHeartStarBurst(new Vector2(0f, 260f), 8);
            SpawnCoinBurst(new Vector2(0f, 260f), 6);
        }

        private void HandleStationReady(string ingredientId)
        {
            if (IsReducedMotion || fxLayer == null) return;
            SpawnHeartStarBurst(new Vector2(0f, -240f), 4);
        }

        public void SpawnCoinBurst(Vector2 localStart, int count)
        {
            if (coinSprite == null || fxLayer == null) return;
            Vector2 localEnd = coinTargetRect != null ? ToLayerLocal(coinTargetRect) : new Vector2(-340f, 760f);

            for (int i = 0; i < count; i++)
            {
                StartCoroutine(FlyCoinRoutine(localStart, localEnd, i * 0.065f));
            }
        }

        public void SpawnHeartStarBurst(Vector2 localStart, int count)
        {
            if (fxLayer == null) return;
            for (int i = 0; i < count; i++)
            {
                Sprite s = (i % 2 == 0 && heartSprite != null) ? heartSprite : sparkleSprite;
                if (s == null) continue;
                StartCoroutine(FloatUpRoutine(s, localStart, new Vector2(Random.Range(-110f, 110f), Random.Range(90f, 180f)), 0.85f, i * 0.05f, 44f));
            }
        }

        public void SpawnSteamBurst(Vector2 localStart, int count)
        {
            if (steamSprite == null || fxLayer == null) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 drift = new Vector2(Random.Range(-55f, 55f), Random.Range(110f, 175f));
                StartCoroutine(FloatUpRoutine(steamSprite, localStart + new Vector2(Random.Range(-40f, 40f), 30f), drift, 1.05f, i * 0.14f, 64f));
            }
        }

        private IEnumerator FlyCoinRoutine(Vector2 start, Vector2 end, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

            Image img = CreateFxImage("CoinFX", coinSprite, 52f);
            RectTransform rt = img.rectTransform;
            Vector2 ctrl = (start + end) * 0.5f + new Vector2(Random.Range(-140f, 140f), 140f);

            float elapsed = 0f;
            const float dur = 0.62f;
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float eased = t * t * (3f - 2f * t);
                Vector2 a = Vector2.Lerp(start, ctrl, eased);
                Vector2 b = Vector2.Lerp(ctrl, end, eased);
                rt.anchoredPosition = Vector2.Lerp(a, b, eased);
                float scale = t < 0.25f ? Mathf.Lerp(0.4f, 1.15f, t / 0.25f) : Mathf.Lerp(1.15f, 0.72f, (t - 0.25f) / 0.75f);
                rt.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            Destroy(img.gameObject);
        }

        private IEnumerator FloatUpRoutine(Sprite spr, Vector2 start, Vector2 offset, float duration, float delay, float size)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

            Image img = CreateFxImage("FloatFX", spr, size);
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition = start;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                rt.anchoredPosition = start + offset * (1f - (1f - t) * (1f - t));
                float scale = t < 0.25f ? Mathf.Lerp(0.3f, 1.15f, t / 0.25f) : Mathf.Lerp(1.15f, 0.90f, (t - 0.25f) / 0.75f);
                rt.localScale = new Vector3(scale, scale, 1f);
                Color c = img.color;
                c.a = t < 0.6f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
                img.color = c;
                yield return null;
            }

            Destroy(img.gameObject);
        }

        private Image CreateFxImage(string name, Sprite spr, float size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(fxLayer, false);
            Image img = go.GetComponent<Image>();
            img.sprite = spr;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            return img;
        }

        private Vector2 ToLayerLocal(RectTransform target)
        {
            Vector3 world = target.TransformPoint(target.rect.center);
            return fxLayer.InverseTransformPoint(world);
        }

        private Vector2 GetPlateLocalOrigin()
        {
            if (plateOriginRect != null) return ToLayerLocal(plateOriginRect);
            return new Vector2(0f, -200f);
        }

        private Vector2 GetSeatOrigin(int seatIdx)
        {
            float x = seatIdx == 0 ? -320f : (seatIdx == 2 ? 320f : 0f);
            return new Vector2(x, 420f);
        }
    }
}
