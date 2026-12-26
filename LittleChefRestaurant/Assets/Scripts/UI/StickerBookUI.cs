using System.Collections.Generic;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Cozy Achievement & World 1 Recipe Sticker Album showing kids their collected badges,
    /// meals served, and friendly recipe reminders!
    /// </summary>
    public class StickerBookUI : MonoBehaviour
    {
        [System.Serializable]
        public class AchievementRowRefs
        {
            public AchievementData data;
            public Image bgImage;
            public Text titleText;
            public Text statusText;
        }

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text statsHeaderText;
        [SerializeField] private Button closeButton;
        [SerializeField] private List<AchievementRowRefs> achievementRows = new List<AchievementRowRefs>();

        private bool listenersBound;
        private bool isOpen;

        private static readonly Color EarnedBg = new Color(0.84f, 0.97f, 0.85f, 1f);
        private static readonly Color PendingBg = new Color(0.98f, 0.94f, 0.84f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;
            if (closeButton != null) closeButton.onClick.AddListener(Hide);
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            RefreshStickers();
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void RefreshStickers()
        {
            SaveData d = SaveManager.EnsureInstance().Data;
            if (d == null) return;

            if (statsHeaderText != null)
            {
                statsHeaderText.text =
                    $"Meals Served: {d.totalMealsServed}   •   Happy: {d.totalHappyCustomers}   •   Burgers: {d.totalBurgersServed}";
            }

            for (int i = 0; i < achievementRows.Count; i++)
            {
                AchievementRowRefs row = achievementRows[i];
                if (row == null || row.data == null) continue;

                bool earned = d.claimedAchievementIds.Contains(row.data.achievementId);
                int progress = GetProgress(d, row.data.metricType);

                if (row.titleText != null)
                {
                    row.titleText.text = earned ? $"★ {row.data.title}" : row.data.title;
                }

                if (row.statusText != null)
                {
                    row.statusText.text = earned
                        ? $"EARNED! (+{row.data.coinReward})"
                        : $"{Mathf.Min(progress, row.data.targetValue)} / {row.data.targetValue}  (+{row.data.coinReward})";
                }

                if (row.bgImage != null)
                {
                    row.bgImage.color = earned ? EarnedBg : PendingBg;
                }
            }
        }

        private static int GetProgress(SaveData d, AchievementMetricType metric)
        {
            if (metric == AchievementMetricType.BurgersServed) return d.totalBurgersServed;
            if (metric == AchievementMetricType.HappyCustomers) return d.totalHappyCustomers;
            if (metric == AchievementMetricType.TotalMealsServed) return d.totalMealsServed;
            if (metric == AchievementMetricType.DecorationsApplied) return d.totalDecorationsApplied;
            int highest = 0;
            for (int i = 0; i < d.levelCompleted.Count; i++)
                if (d.levelCompleted[i]) highest = i + 1;
            return highest;
        }
    }
}
