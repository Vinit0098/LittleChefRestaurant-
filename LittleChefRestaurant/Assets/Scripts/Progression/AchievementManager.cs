using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Tracks lifetime player stats in SaveData and unlocks the 5 core achievements,
    /// awarding 100 Gold Coins strictly ONCE per achievement.
    /// </summary>
    public class AchievementManager : MonoBehaviour
    {
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private List<AchievementData> achievements = new List<AchievementData>();

        private readonly List<AchievementData> newlyUnlockedThisLevel = new List<AchievementData>();

        public IReadOnlyList<AchievementData> NewlyUnlockedThisLevel => newlyUnlockedThisLevel;

        private void OnEnable()
        {
            GameEvents.OnOrderServed += HandleOrderServed;
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderServed -= HandleOrderServed;
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
        }

        public void ResetLevelToastList()
        {
            newlyUnlockedThisLevel.Clear();
        }

        public void EvaluateAll()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData data = sm.Data;
            if (data == null) return;

            for (int i = 0; i < achievements.Count; i++)
            {
                AchievementData ach = achievements[i];
                if (ach == null || string.IsNullOrEmpty(ach.achievementId)) continue;
                if (data.claimedAchievementIds.Contains(ach.achievementId)) continue;

                int currentValue = GetMetricValue(data, ach.metricType);
                if (currentValue >= ach.targetValue)
                {
                    data.claimedAchievementIds.Add(ach.achievementId);
                    newlyUnlockedThisLevel.Add(ach);

                    if (economyManager != null && ach.coinReward > 0)
                    {
                        economyManager.AddCoins(ach.coinReward);
                    }
                    else
                    {
                        data.coins += Mathf.Max(0, ach.coinReward);
                    }

                    GameEvents.RaiseAchievementUnlocked(ach);
                    GameEvents.RaiseHintRequested($"Achievement! {ach.title} (+{ach.coinReward} Coins!)");
                }
            }

            sm.Save();
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData data = sm.Data;
            if (data == null) return;

            data.totalMealsServed++;
            if (order != null)
            {
                if (order.leftHappy) data.totalHappyCustomers++;
                if (order.recipe != null &&
                    (order.recipe.recipeId == "burger" || order.recipe.recipeId == "cheeseburger"))
                {
                    data.totalBurgersServed++;
                }
            }

            EvaluateAll();
        }

        private void HandleLevelCompleted(LevelData level, int stars, int bonusCoins)
        {
            EvaluateAll();
        }

        private static int GetMetricValue(SaveData data, AchievementMetricType metric)
        {
            return metric switch
            {
                AchievementMetricType.BurgersServed => data.totalBurgersServed,
                AchievementMetricType.HappyCustomers => data.totalHappyCustomers,
                AchievementMetricType.TotalMealsServed => data.totalMealsServed,
                AchievementMetricType.DecorationsApplied => data.totalDecorationsApplied,
                AchievementMetricType.HighestLevelCompleted => CountCompletedLevels(data),
                _ => 0
            };
        }

        private static int CountCompletedLevels(SaveData data)
        {
            int highest = 0;
            for (int i = 0; i < data.levelCompleted.Count; i++)
            {
                if (data.levelCompleted[i]) highest = i + 1;
            }
            return highest;
        }
    }
}
