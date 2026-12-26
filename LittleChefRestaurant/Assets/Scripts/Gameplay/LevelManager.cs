using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using LittleChefRestaurant.UI;
using UnityEngine;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Runs level progression (Levels 1-5 in Phase 4), tracks customer objectives,
    /// computes forgiving 1-3 stars, saves progress offline, and opens LevelResultUI.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private CustomerManager customerManager;
        [SerializeField] private AchievementManager achievementManager;
        [SerializeField] private LevelResultUI levelResultUI;
        [SerializeField] private TutorialOverlayUI tutorialOverlayUI;

        [Header("Levels (World 1)")]
        [SerializeField] private List<LevelData> levels = new List<LevelData>();

        private LevelData activeLevel;
        private int activeLevelIndex;
        private int customersServed;
        private int happyCustomers;
        private int orderCoinsEarned;
        private bool isLevelFinished;

        public LevelData ActiveLevel => activeLevel;
        public int CustomersServed => customersServed;
        public int TargetCustomers => activeLevel != null ? activeLevel.targetCustomersToServe : 0;
        public bool HasNextLevel => activeLevelIndex + 1 < levels.Count;

        private void OnEnable()
        {
            GameEvents.OnOrderServed += HandleOrderServed;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderServed -= HandleOrderServed;
        }

        public void StartCurrentSavedLevel()
        {
            if (levels == null || levels.Count == 0)
            {
                if (customerManager != null) customerManager.StartInitialCustomers();
                return;
            }

            SaveManager sm = SaveManager.EnsureInstance();
            int savedIdx = sm != null && sm.Data != null ? sm.Data.currentLevelIndex : 0;
            activeLevelIndex = Mathf.Clamp(savedIdx, 0, levels.Count - 1);
            StartLevel(activeLevelIndex);
        }

        public void StartLevel(int index)
        {
            if (levels == null || levels.Count == 0) return;

            activeLevelIndex = Mathf.Clamp(index, 0, levels.Count - 1);
            activeLevel = levels[activeLevelIndex];
            customersServed = 0;
            happyCustomers = 0;
            orderCoinsEarned = 0;
            isLevelFinished = false;

            SaveManager sm = SaveManager.EnsureInstance();
            if (sm != null && sm.Data != null)
            {
                sm.Data.currentLevelIndex = activeLevelIndex;
                sm.Save();
            }

            if (achievementManager != null) achievementManager.ResetLevelToastList();
            if (levelResultUI != null) levelResultUI.Hide();
            if (orderManager != null) orderManager.ClearAllOrders();

            if (tutorialOverlayUI != null)
            {
                tutorialOverlayUI.SetTutorialActive(activeLevel != null && activeLevel.hasVisualTutorial);
            }

            if (customerManager != null && activeLevel != null)
            {
                customerManager.ConfigureForLevel(
                    activeLevel.allowedCustomers,
                    activeLevel.allowedRecipes,
                    activeLevel.maxSimultaneousCustomers,
                    activeLevel.targetCustomersToServe
                );
                customerManager.StartInitialCustomers();
            }

            GameEvents.RaiseLevelStarted(activeLevel);
            GameEvents.RaiseLevelProgressChanged(customersServed, TargetCustomers);
        }

        public void StartNextLevel()
        {
            if (HasNextLevel)
            {
                StartLevel(activeLevelIndex + 1);
            }
            else
            {
                StartLevel(activeLevelIndex);
            }
        }

        public void ReplayLevel()
        {
            StartLevel(activeLevelIndex);
        }

        private void HandleOrderServed(ActiveOrder order, int coinsAwarded)
        {
            if (isLevelFinished || activeLevel == null) return;

            customersServed++;
            orderCoinsEarned += coinsAwarded;
            if (order == null || order.leftHappy)
            {
                happyCustomers++;
            }

            GameEvents.RaiseLevelProgressChanged(customersServed, activeLevel.targetCustomersToServe);

            if (customersServed >= activeLevel.targetCustomersToServe)
            {
                CompleteActiveLevel();
            }
        }

        private void CompleteActiveLevel()
        {
            if (isLevelFinished || activeLevel == null) return;
            isLevelFinished = true;

            if (customerManager != null) customerManager.StopSpawningMore();
            if (tutorialOverlayUI != null) tutorialOverlayUI.SetTutorialActive(false);

            // Forgiving 1-3 stars (always at least 1 star for completing!).
            float happyRatio = customersServed > 0 ? (float)happyCustomers / customersServed : 1f;
            int stars = 1;
            if (happyRatio >= activeLevel.threeStarHappyRatio) stars = 3;
            else if (happyRatio >= activeLevel.twoStarHappyRatio) stars = 2;

            int bonusCoins = Mathf.Max(0, activeLevel.completionCoinReward);
            if (economyManager != null && bonusCoins > 0)
            {
                economyManager.AddCoins(bonusCoins);
            }

            SaveManager sm = SaveManager.EnsureInstance();
            string unlockedRecipeName = string.Empty;
            if (sm != null && sm.Data != null)
            {
                sm.Data.EnsureListSizes(Mathf.Max(30, levels.Count));
                sm.Data.levelCompleted[activeLevelIndex] = true;
                sm.Data.levelStars[activeLevelIndex] = Mathf.Max(sm.Data.levelStars[activeLevelIndex], stars);

                if (activeLevelIndex + 1 > sm.Data.unlockedLevelIndex)
                {
                    sm.Data.unlockedLevelIndex = Mathf.Min(levels.Count - 1, activeLevelIndex + 1);
                }

                if (activeLevel.unlocksRecipeOnComplete != null)
                {
                    string rid = activeLevel.unlocksRecipeOnComplete.recipeId;
                    if (!sm.Data.unlockedRecipeIds.Contains(rid))
                    {
                        sm.Data.unlockedRecipeIds.Add(rid);
                    }
                    unlockedRecipeName = activeLevel.unlocksRecipeOnComplete.displayName;
                }

                if (HasNextLevel)
                {
                    sm.Data.currentLevelIndex = activeLevelIndex + 1;
                }

                sm.Save();
            }

            GameEvents.RaiseLevelCompleted(activeLevel, stars, bonusCoins);

            if (levelResultUI != null)
            {
                var achs = achievementManager != null ? achievementManager.NewlyUnlockedThisLevel : null;
                levelResultUI.ShowResult(
                    activeLevel,
                    stars,
                    customersServed,
                    orderCoinsEarned + bonusCoins,
                    bonusCoins,
                    unlockedRecipeName,
                    achs,
                    HasNextLevel
                );
            }
        }
    }
}
