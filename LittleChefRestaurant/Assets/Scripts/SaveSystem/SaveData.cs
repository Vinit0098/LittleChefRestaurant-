using System;
using System.Collections.Generic;

namespace LittleChefRestaurant.SaveSystem
{
    [Serializable]
    public class DecorationSelection
    {
        public string slot;
        public string decorationId;

        public DecorationSelection() { }
        public DecorationSelection(string slot, string decorationId)
        {
            this.slot = slot;
            this.decorationId = decorationId;
        }
    }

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

        // Phase 5 Upgrades (ONLY Better Stove, More Tables, Better Counter — NO oven, NO fridge!)
        public int betterStoveLevel;
        public int moreTablesLevel;
        public int betterCounterLevel;

        // Phase 5 Decorations
        public List<string> ownedDecorationIds = new List<string>();
        public List<DecorationSelection> equippedDecorations = new List<DecorationSelection>();

        public int totalMealsServed;
        public int totalHappyCustomers;
        public int totalBurgersServed;
        public int totalDecorationsApplied;

        // Phase 6 Audio & Accessibility Settings
        public bool musicEnabled = true;
        public bool sfxEnabled = true;
        public bool largeTextEnabled;
        public bool reducedMotion;

        // Option C: Offline Daily Challenge (zero streak penalty, 100% offline!)
        public string lastDailyChallengeDate = "";
        public int dailyChallengeProgress;
        public bool dailyChallengeClaimed;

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
                betterStoveLevel = 0,
                moreTablesLevel = 0,
                betterCounterLevel = 0,
                ownedDecorationIds = new List<string>(),
                equippedDecorations = new List<DecorationSelection>(),
                totalMealsServed = 0,
                totalHappyCustomers = 0,
                totalBurgersServed = 0,
                totalDecorationsApplied = 0,
                musicEnabled = true,
                sfxEnabled = true,
                largeTextEnabled = false,
                reducedMotion = false,
                lastDailyChallengeDate = "",
                dailyChallengeProgress = 0,
                dailyChallengeClaimed = false
            };
        }

        public void EnsureListSizes(int levelCount)
        {
            if (levelStars == null) levelStars = new List<int>();
            if (levelCompleted == null) levelCompleted = new List<bool>();
            if (unlockedRecipeIds == null) unlockedRecipeIds = new List<string>();
            if (claimedAchievementIds == null) claimedAchievementIds = new List<string>();
            if (ownedDecorationIds == null) ownedDecorationIds = new List<string>();
            if (equippedDecorations == null) equippedDecorations = new List<DecorationSelection>();

            while (levelStars.Count < levelCount) levelStars.Add(0);
            while (levelCompleted.Count < levelCount) levelCompleted.Add(false);
        }

        public bool HasAnyProgress()
        {
            if (coins > 0 || totalMealsServed > 0 || currentLevelIndex > 0) return true;
            if (betterStoveLevel > 0 || moreTablesLevel > 0 || betterCounterLevel > 0) return true;
            for (int i = 0; i < levelCompleted.Count; i++)
            {
                if (levelCompleted[i]) return true;
            }
            return false;
        }
    }
}
