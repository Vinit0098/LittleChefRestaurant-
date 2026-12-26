using LittleChefRestaurant.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Cozy offline Daily Chef Challenge popup (+50 Gold Coins, zero streak punishment!).
    /// </summary>
    public class DailyChallengeUI : MonoBehaviour
    {
        [SerializeField] private DailyChallengeManager dailyManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text challengeTitleText;
        [SerializeField] private Text progressText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Button claimButton;
        [SerializeField] private Text claimButtonText;
        [SerializeField] private Image claimButtonImage;
        [SerializeField] private Button closeButton;

        private bool listenersBound;
        private bool isOpen;

        private static readonly Color ReadyColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color WaitColor = new Color(0.66f, 0.68f, 0.70f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;
            if (claimButton != null) claimButton.onClick.AddListener(HandleClaimClicked);
            if (closeButton != null) closeButton.onClick.AddListener(Hide);
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            DailyGoalNotificationUI notif = FindAnyObjectByType<DailyGoalNotificationUI>(FindObjectsInactive.Include);
            if (notif != null) notif.HideToast();
            if (feedbackText != null) feedbackText.text = "100% Offline • Bonus coins every day!";
            RefreshUI();
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void HandleClaimClicked()
        {
            if (dailyManager == null) return;
            dailyManager.TryClaimReward(out string msg);
            if (feedbackText != null) feedbackText.text = msg;
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (dailyManager == null) return;
            if (challengeTitleText != null) challengeTitleText.text = dailyManager.ChallengeTitle;
            if (progressText != null) progressText.text = $"Progress: {dailyManager.CurrentProgress} / {dailyManager.TargetCount}";

            bool canClaim = dailyManager.CanClaim;
            bool claimed = dailyManager.IsClaimed;

            if (claimButtonText != null)
            {
                claimButtonText.text = claimed ? "CLAIMED ✓" : (canClaim ? $"CLAIM (+{DailyChallengeManager.DailyRewardCoins})" : "KEEP COOKING!");
            }

            if (claimButtonImage != null)
            {
                claimButtonImage.color = canClaim ? ReadyColor : WaitColor;
            }

            if (claimButton != null)
            {
                claimButton.interactable = canClaim;
            }
        }
    }
}
