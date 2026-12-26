using System.Collections;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Shows a cheerful non-blocking pop-up toast when the offline Daily Goal completes,
    /// and keeps a gentle "!" badge dot on the 3-line Quick Menu button (and inside on Daily Goal)
    /// until the player opens the 3-line menu and claims their +50 Gold Coins.
    /// </summary>
    public class DailyGoalNotificationUI : MonoBehaviour
    {
        [SerializeField] private DailyChallengeManager dailyManager;
        [SerializeField] private GameObject toastRoot;
        [SerializeField] private RectTransform toastCardRect;
        [SerializeField] private Button toastButton;
        [SerializeField] private Button dismissButton;
        [SerializeField] private DailyChallengeUI dailyChallengeUI;
        [SerializeField] private GameObject quickMenuBadge;
        [SerializeField] private GameObject dailyButtonBadge;
        [SerializeField] private float autoHideSeconds = 6f;

        private Coroutine toastCoroutine;
        private Vector2 restAnchoredPos;
        private bool hasCapturedPos;
        private bool listenersBound;

        private void Awake()
        {
            CaptureRestPos();
            BindOnce();
            if (toastRoot != null) toastRoot.SetActive(false);
        }

        private void Start()
        {
            RefreshBadges();
        }

        private void OnEnable()
        {
            BindOnce();
            GameEvents.OnDailyGoalReady += HandleDailyGoalReady;
            GameEvents.OnDailyGoalClaimed += HandleDailyGoalClaimed;
            RefreshBadges();
        }

        private void OnDisable()
        {
            GameEvents.OnDailyGoalReady -= HandleDailyGoalReady;
            GameEvents.OnDailyGoalClaimed -= HandleDailyGoalClaimed;
        }

        private void Update()
        {
            if (quickMenuBadge == null || !quickMenuBadge.activeSelf) return;

            SaveManager sm = SaveManager.Instance;
            if (sm != null && sm.Data != null && sm.Data.reducedMotion)
            {
                quickMenuBadge.transform.localScale = Vector3.one;
                return;
            }

            float s = 1f + 0.12f * Mathf.Sin(Time.unscaledTime * 5.2f);
            quickMenuBadge.transform.localScale = new Vector3(s, s, 1f);
        }

        private void CaptureRestPos()
        {
            if (hasCapturedPos || toastCardRect == null) return;
            restAnchoredPos = toastCardRect.anchoredPosition;
            hasCapturedPos = true;
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;
            if (toastButton != null) toastButton.onClick.AddListener(HandleToastClicked);
            if (dismissButton != null) dismissButton.onClick.AddListener(HideToast);
        }

        public void RefreshBadges()
        {
            bool show = dailyManager != null && dailyManager.CanClaim;
            if (quickMenuBadge != null) quickMenuBadge.SetActive(show);
            if (dailyButtonBadge != null) dailyButtonBadge.SetActive(show);
        }

        private void HandleDailyGoalReady()
        {
            RefreshBadges();
            ShowToast();
        }

        private void HandleDailyGoalClaimed()
        {
            RefreshBadges();
            HideToast();
        }

        public void ShowToast()
        {
            if (toastRoot == null) return;
            CaptureRestPos();

            toastRoot.SetActive(true);
            transform.SetAsLastSibling();

            if (toastCoroutine != null) StopCoroutine(toastCoroutine);
            if (isActiveAndEnabled)
            {
                toastCoroutine = StartCoroutine(AnimateToastRoutine());
            }
        }

        public void HideToast()
        {
            if (toastCoroutine != null)
            {
                StopCoroutine(toastCoroutine);
                toastCoroutine = null;
            }
            if (toastRoot != null) toastRoot.SetActive(false);
        }

        private void HandleToastClicked()
        {
            HideToast();
            if (dailyChallengeUI != null) dailyChallengeUI.Open();
        }

        private IEnumerator AnimateToastRoutine()
        {
            bool reduce = SaveManager.Instance != null && SaveManager.Instance.Data != null && SaveManager.Instance.Data.reducedMotion;

            if (toastCardRect != null && !reduce)
            {
                Vector2 startPos = restAnchoredPos + new Vector2(0f, 160f);
                float t = 0f;
                const float slideIn = 0.28f;
                while (t < slideIn)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(t / slideIn);
                    float ease = 1f - Mathf.Pow(1f - k, 3f);
                    toastCardRect.anchoredPosition = Vector2.LerpUnclamped(startPos, restAnchoredPos, ease);
                    yield return null;
                }
                toastCardRect.anchoredPosition = restAnchoredPos;
            }
            else if (toastCardRect != null)
            {
                toastCardRect.anchoredPosition = restAnchoredPos;
            }

            yield return new WaitForSecondsRealtime(autoHideSeconds);

            if (toastCardRect != null && !reduce)
            {
                Vector2 endPos = restAnchoredPos + new Vector2(0f, 160f);
                float t = 0f;
                const float slideOut = 0.22f;
                while (t < slideOut)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(t / slideOut);
                    toastCardRect.anchoredPosition = Vector2.Lerp(restAnchoredPos, endPos, k * k);
                    yield return null;
                }
                toastCardRect.anchoredPosition = restAnchoredPos;
            }

            if (toastRoot != null) toastRoot.SetActive(false);
            toastCoroutine = null;
        }
    }
}
