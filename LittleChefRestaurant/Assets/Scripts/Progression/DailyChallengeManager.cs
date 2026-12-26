using System;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Friendly 100% offline Daily Chef Challenge (+50 Gold Coins, zero streak punishment!).
    /// Cycles cleanly using the local device date.
    /// </summary>
    public class DailyChallengeManager : MonoBehaviour
    {
        public const int DailyRewardCoins = 50;

        [SerializeField] private EconomyManager economyManager;

        private int goalType; // 0 = serve any 3 orders, 1 = serve 2 burgers, 2 = serve 2 happy guests

        public string ChallengeTitle
        {
            get
            {
                RefreshDate();
                return goalType switch
                {
                    1 => "Burger Day: Serve 2 Burgers",
                    2 => "Smile Day: Make 2 Happy Guests",
                    _ => "Chef Day: Serve Any 3 Orders"
                };
            }
        }

        public int TargetCount => goalType == 0 ? 3 : 2;
        public int CurrentProgress { get { RefreshDate(); return SaveManager.EnsureInstance().Data.dailyChallengeProgress; } }
        public bool IsClaimed { get { RefreshDate(); return SaveManager.EnsureInstance().Data.dailyChallengeClaimed; } }
        public bool CanClaim => !IsClaimed && CurrentProgress >= TargetCount;

        private void OnEnable()
        {
            GameEvents.OnOrderServed += HandleOrderServed;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderServed -= HandleOrderServed;
        }

        private void RefreshDate()
        {
            string nowKey = DateTime.Now.ToString("yyyy-MM-dd");
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;
            if (d == null) return;

            goalType = Mathf.Abs(DateTime.Now.DayOfYear) % 3;
            if (d.lastDailyChallengeDate != nowKey)
            {
                d.lastDailyChallengeDate = nowKey;
                d.dailyChallengeProgress = 0;
                d.dailyChallengeClaimed = false;
                sm.Save();
            }
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            RefreshDate();
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;
            if (d == null || d.dailyChallengeClaimed) return;

            bool counts = goalType switch
            {
                1 => order != null && order.recipe != null &&
                     (order.recipe.recipeId == "burger" || order.recipe.recipeId == "cheeseburger"),
                2 => order == null || order.leftHappy,
                _ => true
            };

            if (counts)
            {
                bool wasDone = d.dailyChallengeProgress >= TargetCount;
                d.dailyChallengeProgress = Mathf.Min(TargetCount, d.dailyChallengeProgress + 1);
                sm.Save();
                if (!wasDone && d.dailyChallengeProgress >= TargetCount)
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayReadyChime();
                    GameEvents.RaiseDailyGoalReady();
                    GameEvents.RaiseHintRequested($"Daily Goal complete! Open Menu -> Daily Goal for +{DailyRewardCoins} Coins!");
                }
            }
        }

        public bool TryClaimReward(out string message)
        {
            RefreshDate();
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;
            if (d.dailyChallengeClaimed)
            {
                message = "Today's reward is already claimed! Come back tomorrow.";
                return false;
            }

            if (d.dailyChallengeProgress < TargetCount)
            {
                message = $"Keep cooking! {d.dailyChallengeProgress} / {TargetCount} done.";
                return false;
            }

            d.dailyChallengeClaimed = true;
            sm.Save();

            if (economyManager != null) economyManager.AddCoins(DailyRewardCoins);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUnlock();
            message = $"Claimed +{DailyRewardCoins} Gold Coins! Great job Chef!";
            GameEvents.RaiseDailyGoalClaimed();
            GameEvents.RaiseHintRequested(message);
            return true;
        }
    }
}
