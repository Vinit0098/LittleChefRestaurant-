using System;
using System.Collections.Generic;

namespace LittleChefRestaurant.SaveSystem
{
    /// <summary>
    /// Versioned offline JSON save payload for Little Chef Restaurant.
    /// Version 1.0 uses Gold Coins ONLY (zero gems anywhere in save data).
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int schemaVersion = 1;
        public int coins;

        public int currentLevelIndex;
        public int unlockedLevelIndex;
        public List<int> levelStars = new List<int>();
        public List<bool> levelCompleted = new List<bool>();

        public List<string> unlockedRecipeIds = new List<string>();
        public List<string> claimedAchievementIds = new List<string>();

        public int totalMealsServed;
        public int totalHappyCustomers;
        public int totalBurgersServed;
        public int totalDecorationsApplied;

        public static SaveData CreateDefault()
        {
            return new SaveData
            {
                schemaVersion = 1,
                coins = 0,
                currentLevelIndex = 0,
                unlockedLevelIndex = 0,
                levelStars = new List<int>(),
                levelCompleted = new List<bool>(),
                unlockedRecipeIds = new List<string> { "burger" },
                claimedAchievementIds = new List<string>(),
                totalMealsServed = 0,
                totalHappyCustomers = 0,
                totalBurgersServed = 0,
                totalDecorationsApplied = 0
            };
        }

        public void EnsureListSizes(int levelCount)
        {
            if (levelStars == null) levelStars = new List<int>();
            if (levelCompleted == null) levelCompleted = new List<bool>();
            if (unlockedRecipeIds == null) unlockedRecipeIds = new List<string>();
            if (claimedAchievementIds == null) claimedAchievementIds = new List<string>();

            while (levelStars.Count < levelCount) levelStars.Add(0);
            while (levelCompleted.Count < levelCount) levelCompleted.Add(false);
        }

        public bool HasAnyProgress()
        {
            if (coins > 0 || totalMealsServed > 0 || currentLevelIndex > 0) return true;
            for (int i = 0; i < levelCompleted.Count; i++)
            {
                if (levelCompleted[i]) return true;
            }
            return false;
        }
    }
}
