using System.Collections;
using LittleChefRestaurant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Low-pressure interactive cooking station controller supporting:
    /// - Stove flip cue (Cooked Patty / Cooked Sausage)
    /// - Fryer bubbling timer (Golden Fries)
    /// - Drink Station live pouring stream + rising golden liquid + visible green fill line!
    /// Never burns or punishes children!
    /// </summary>
    public class StationController : MonoBehaviour
    {
        public enum StationMode
        {
            GrillFlip = 0,
            FryerBubble = 1,
            DrinkFillLine = 2
        }

        [Header("Station Config")]
        [SerializeField] private StationType stationType = StationType.Stove;
        [SerializeField] private StationMode stationMode = StationMode.GrillFlip;
        [SerializeField] private string readyIngredientId = "patty_cooked";
        [SerializeField] private string itemDisplayName = "Patty";
        [SerializeField] private float cookDurationSeconds = 2.6f;

        [Header("UI Controls")]
        [SerializeField] private Button actionButton;
        [SerializeField] private Text actionButtonText;
        [SerializeField] private Image actionButtonImage;
        [SerializeField] private Image progressFillImage;
        [SerializeField] private Image itemIconImage;
        [SerializeField] private Text statusText;
        [SerializeField] private GameObject cueBadge;
        [SerializeField] private Text cueBadgeText;

        [Header("Drink Pour Animation (Optional)")]
        [SerializeField] private Image drinkLiquidFillImage;
        [SerializeField] private GameObject pourStreamObject;
        [SerializeField] private RectTransform pourStreamRect;
        [SerializeField] private GameObject cupFillLineObject;

        [Header("Optional Sprites")]
        [SerializeField] private Sprite rawSprite;
        [SerializeField] private Sprite readySprite;

        private enum WorkState
        {
            Idle = 0,
            Cooking = 1,
            NeedsActionCue = 2,
            Ready = 3
        }

        private WorkState state = WorkState.Idle;
        private float progress;
        private bool flippedOnce;
        private float pulseTime;
        private Coroutine bounceRoutine;
        private Vector2 baseIconPos;
        private bool hasBaseIconPos;

        private static readonly Color IdleColor = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color CueColor = new Color(0.98f, 0.78f, 0.16f, 1f);
        private static readonly Color ReadyColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color FillCookingColor = new Color(0.98f, 0.70f, 0.18f, 1f);

        private float speedMultiplier = 1f;

        public string ReadyIngredientId => readyIngredientId;
        public bool IsReady => state == WorkState.Ready;
        public bool IsCooking => state == WorkState.Cooking;
        public StationType StationType => stationType;

        public void SetCookSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Clamp(multiplier, 0.5f, 3f);
        }

        private void Awake()
        {
            if (itemIconImage != null && !hasBaseIconPos)
            {
                baseIconPos = itemIconImage.rectTransform.anchoredPosition;
                hasBaseIconPos = true;
            }
            if (actionButton != null)
            {
                actionButton.onClick.AddListener(HandleActionClicked);
            }

            ResetStation();
        }

        private void OnDestroy()
        {
            if (actionButton != null)
            {
                actionButton.onClick.RemoveListener(HandleActionClicked);
            }
        }

        private void Update()
        {
            if (state == WorkState.Cooking)
            {
                float speed = (stationMode == StationMode.DrinkFillLine ? 0.52f : (1f / Mathf.Max(0.5f, cookDurationSeconds))) * speedMultiplier;
                progress += Time.deltaTime * speed;

                // Subtle live shimmer on the falling lemonade stream while pouring!
                if (stationMode == StationMode.DrinkFillLine && pourStreamRect != null)
                {
                    float shimmer = 1f + Mathf.Sin(Time.unscaledTime * 24f) * 0.12f;
                    pourStreamRect.localScale = new Vector3(shimmer, 1f, 1f);
                }

                // Gentle sizzle wiggle on stove, or dipping oil bubble bob on deep fryer!
                if (stationMode == StationMode.FryerBubble && itemIconImage != null && bounceRoutine == null)
                {
                    if (!hasBaseIconPos) { baseIconPos = itemIconImage.rectTransform.anchoredPosition; hasBaseIconPos = true; }
                    float dip = -8f + Mathf.Sin(Time.unscaledTime * 10f) * 3.5f;
                    float jiggle = Mathf.Sin(Time.unscaledTime * 19f) * 2.2f;
                    itemIconImage.rectTransform.anchoredPosition = baseIconPos + new Vector2(jiggle, dip);
                    itemIconImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 14f) * 3.5f);
                }
                else if (stationMode != StationMode.DrinkFillLine && itemIconImage != null && bounceRoutine == null)
                {
                    float wobble = Mathf.Sin(Time.unscaledTime * 16f) * 2.5f;
                    itemIconImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, wobble);
                }

                if (stationMode == StationMode.GrillFlip && !flippedOnce && progress >= 0.50f)
                {
                    progress = 0.50f;
                    state = WorkState.NeedsActionCue;
                    if (itemIconImage != null) itemIconImage.rectTransform.localRotation = Quaternion.identity;
                    UpdateVisuals();
                    GameEvents.RaiseHintRequested($"Sizzle! Tap FLIP on the {itemDisplayName}!");
                    return;
                }

                if (stationMode == StationMode.DrinkFillLine && progress >= 0.78f)
                {
                    // Gentle pause right inside the green fill-line zone!
                    progress = 0.80f;
                    state = WorkState.NeedsActionCue;
                    UpdateVisuals();
                    GameEvents.RaiseHintRequested("Right at the green line! Tap STOP & FINISH!");
                    return;
                }

                if (progress >= 1f)
                {
                    progress = 1f;
                    CompleteItem();
                }
                else
                {
                    UpdateProgressBar();
                }
            }
            else if (state == WorkState.NeedsActionCue && cueBadge != null)
            {
                pulseTime += Time.unscaledDeltaTime * 5f;
                float scale = 1f + Mathf.Sin(pulseTime) * 0.08f;
                cueBadge.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        public void ResetStation()
        {
            state = WorkState.Idle;
            progress = 0f;
            flippedOnce = false;
            if (bounceRoutine != null) { StopCoroutine(bounceRoutine); bounceRoutine = null; }
            if (cueBadge != null) cueBadge.transform.localScale = Vector3.one;
            if (itemIconImage != null)
            {
                if (hasBaseIconPos) itemIconImage.rectTransform.anchoredPosition = baseIconPos;
                itemIconImage.rectTransform.localScale = Vector3.one;
                itemIconImage.rectTransform.localRotation = Quaternion.identity;
            }
            if (pourStreamObject != null) pourStreamObject.SetActive(false);
            if (drinkLiquidFillImage != null) drinkLiquidFillImage.fillAmount = 0f;
            UpdateVisuals();
        }

        public void ConsumeReadyItem()
        {
            ResetStation();
        }

        private void HandleActionClicked()
        {
            switch (state)
            {
                case WorkState.Idle:
                    state = WorkState.Cooking;
                    progress = 0f;
                    flippedOnce = false;
                    UpdateVisuals();
                    if (stationMode == StationMode.DrinkFillLine)
                    {
                        GameEvents.RaiseHintRequested("Pouring Lemonade to the green line!");
                    }
                    else if (stationMode == StationMode.FryerBubble)
                    {
                        if (AudioManager.Instance != null) AudioManager.Instance.PlaySizzle();
                        GameEvents.RaiseHintRequested("Frying golden crispy fries!");
                    }
                    else
                    {
                        if (AudioManager.Instance != null) AudioManager.Instance.PlaySizzle();
                        GameEvents.RaiseHintRequested($"Cooking {itemDisplayName} on the Stove!");
                    }
                    break;

                case WorkState.NeedsActionCue:
                    if (stationMode == StationMode.GrillFlip)
                    {
                        flippedOnce = true;
                        state = WorkState.Cooking;
                        if (cueBadge != null) cueBadge.transform.localScale = Vector3.one;
                        TriggerFlipSpin();
                        UpdateVisuals();
                        GameEvents.RaiseHintRequested($"Nice flip! Finishing your {itemDisplayName}!");
                    }
                    else if (stationMode == StationMode.DrinkFillLine)
                    {
                        progress = 1f;
                        CompleteItem();
                    }
                    break;

                case WorkState.Ready:
                    GameEvents.RaiseHintRequested($"{itemDisplayName} is ready! Switch to Counter or tap Serve!");
                    GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
                    break;
            }
        }

        private void CompleteItem()
        {
            state = WorkState.Ready;
            if (cueBadge != null) cueBadge.transform.localScale = Vector3.one;
            if (itemIconImage != null)
            {
                itemIconImage.rectTransform.localRotation = Quaternion.identity;
                if (hasBaseIconPos)
                {
                    // Lift golden fries up cleanly out of the oil basket when READY!
                    float liftY = stationMode == StationMode.FryerBubble ? 16f : 0f;
                    itemIconImage.rectTransform.anchoredPosition = baseIconPos + new Vector2(0f, liftY);
                }
            }
            if (pourStreamObject != null) pourStreamObject.SetActive(false);
            UpdateVisuals();
            TriggerItemBounce();
            GameEvents.RaiseStationItemReady(readyIngredientId);
            GameEvents.RaiseHintRequested($"{itemDisplayName} is ready! Head back to the Counter!");
            GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
        }

        private void TriggerFlipSpin()
        {
            if (itemIconImage == null) return;
            if (bounceRoutine != null) StopCoroutine(bounceRoutine);
            bounceRoutine = StartCoroutine(FlipSpinRoutine(itemIconImage.rectTransform));
        }

        private IEnumerator FlipSpinRoutine(RectTransform rt)
        {
            if (!hasBaseIconPos && rt != null) { baseIconPos = rt.anchoredPosition; hasBaseIconPos = true; }
            Vector2 basePos = baseIconPos;
            float elapsed = 0f;
            const float dur = 0.36f;
            bool swapped = false;
            while (elapsed < dur)
            {
                if (rt == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float arcY = Mathf.Sin(t * Mathf.PI) * 54f;
                float scaleX = Mathf.Abs(Mathf.Cos(t * Mathf.PI));
                scaleX = Mathf.Max(0.12f, scaleX);

                if (!swapped && t >= 0.5f)
                {
                    swapped = true;
                    if (itemIconImage != null && readySprite != null)
                    {
                        itemIconImage.sprite = readySprite;
                    }
                }

                rt.anchoredPosition = basePos + new Vector2(0f, arcY);
                rt.localScale = new Vector3(scaleX * 1.12f, 1.12f, 1f);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * Mathf.PI * 2f) * 14f);
                yield return null;
            }
            if (rt != null)
            {
                rt.anchoredPosition = basePos;
                rt.localScale = Vector3.one;
                rt.localRotation = Quaternion.identity;
            }
            bounceRoutine = null;
        }

        private void TriggerItemBounce()
        {
            if (itemIconImage == null) return;
            if (bounceRoutine != null) StopCoroutine(bounceRoutine);
            bounceRoutine = StartCoroutine(ItemPopRoutine(itemIconImage.rectTransform));
        }

        private IEnumerator ItemPopRoutine(RectTransform rt)
        {
            float elapsed = 0f;
            const float dur = 0.28f;
            while (elapsed < dur)
            {
                if (rt == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float s = t < 0.4f ? Mathf.Lerp(1f, 1.15f, t / 0.4f) : Mathf.Lerp(1.15f, 1f, (t - 0.4f) / 0.6f);
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            if (rt != null) rt.localScale = Vector3.one;
            bounceRoutine = null;
        }

        private void UpdateProgressBar()
        {
            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = Mathf.Clamp01(progress);
                progressFillImage.color = state == WorkState.Ready ? ReadyColor : FillCookingColor;
            }

            // Smoothly raise the visible golden lemonade inside the cup while pouring!
            if (drinkLiquidFillImage != null)
            {
                float liquidRatio = state == WorkState.Ready ? 0.90f : Mathf.Clamp01(progress * 0.90f);
                drinkLiquidFillImage.fillAmount = state == WorkState.Ready ? 0f : liquidRatio;
            }
        }

        private void UpdateVisuals()
        {
            UpdateProgressBar();

            if (pourStreamObject != null)
            {
                pourStreamObject.SetActive(stationMode == StationMode.DrinkFillLine && state == WorkState.Cooking);
            }

            if (cupFillLineObject != null)
            {
                cupFillLineObject.SetActive(stationMode == StationMode.DrinkFillLine && state != WorkState.Ready);
            }

            if (itemIconImage != null)
            {
                Sprite target = state == WorkState.Ready && readySprite != null ? readySprite : rawSprite;
                if (target != null)
                {
                    itemIconImage.sprite = target;
                    itemIconImage.preserveAspect = true;
                }
            }

            if (cueBadge != null)
            {
                cueBadge.SetActive(state == WorkState.NeedsActionCue || state == WorkState.Ready);
                if (cueBadgeText != null)
                {
                    cueBadgeText.text = state == WorkState.Ready
                        ? "READY!"
                        : (stationMode == StationMode.DrinkFillLine ? "FILL LINE!" : "FLIP!");
                }
            }

            if (actionButtonText != null && actionButtonImage != null)
            {
                switch (state)
                {
                    case WorkState.Idle:
                        actionButtonText.text = stationMode == StationMode.DrinkFillLine
                            ? "POUR LEMONADE"
                            : (stationMode == StationMode.FryerBubble ? "FRY POTATOES" : $"COOK {itemDisplayName.ToUpper()}");
                        actionButtonImage.color = IdleColor;
                        break;
                    case WorkState.Cooking:
                        actionButtonText.text = stationMode == StationMode.DrinkFillLine ? "POURING..." : "COOKING...";
                        actionButtonImage.color = FillCookingColor;
                        break;
                    case WorkState.NeedsActionCue:
                        actionButtonText.text = stationMode == StationMode.DrinkFillLine ? "STOP AT LINE!" : "FLIP NOW!";
                        actionButtonImage.color = CueColor;
                        break;
                    case WorkState.Ready:
                        string shortName = itemDisplayName.StartsWith("Golden ") ? itemDisplayName.Substring(7) : itemDisplayName;
                        actionButtonText.text = $"{shortName.ToUpper()} READY ✓";
                        actionButtonImage.color = ReadyColor;
                        break;
                }
            }

            if (statusText != null)
            {
                switch (state)
                {
                    case WorkState.Idle:
                        statusText.text = $"Tap button to start {itemDisplayName}";
                        break;
                    case WorkState.Cooking:
                        statusText.text = stationMode == StationMode.DrinkFillLine
                            ? "Watch the lemonade fill to the green line..."
                            : "Sizzling nicely...";
                        break;
                    case WorkState.NeedsActionCue:
                        statusText.text = stationMode == StationMode.DrinkFillLine
                            ? "Right at the green fill line!"
                            : "Tap FLIP to cook the other side!";
                        break;
                    case WorkState.Ready:
                        statusText.text = $"{itemDisplayName} is ready to add on the Counter!";
                        break;
                }
            }
        }
    }
}
