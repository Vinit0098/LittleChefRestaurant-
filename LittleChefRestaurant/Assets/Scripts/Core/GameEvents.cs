using System;
using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.Progression;
using Unity.Scripting.LifecycleManagement;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Decoupled event hub so gameplay, cooking stations, customers, progression, economy, and UI stay modular.
    /// </summary>
    [AutoStaticsCleanup]
    public static partial class GameEvents
    {
        public static event Action<int> OnCoinsChanged;
        public static event Action<ActiveOrder> OnOrderCreated;
        public static event Action<ActiveOrder> OnOrderSelected;
        public static event Action<IReadOnlyList<ActiveOrder>> OnOrderQueueChanged;
        public static event Action<ActiveOrder, int> OnOrderServed;
        public static event Action<string> OnHintRequested;
        public static event Action<int, int> OnPlateProgressChanged;
        public static event Action<IngredientData> OnIngredientAdded;
        public static event Action OnPlateCleared;
        public static event Action<StationType> OnStationChanged;
        public static event Action<StationType> OnSuggestedStationChanged;
        public static event Action<string> OnStationItemReady;
        public static event Action<CustomerController> OnCustomerServed;
        public static event Action<LevelData> OnLevelStarted;
        public static event Action<int, int> OnLevelProgressChanged;
        public static event Action<LevelData, int, int> OnLevelCompleted;
        public static event Action<AchievementData> OnAchievementUnlocked;
        public static event Action OnDailyGoalReady;
        public static event Action OnDailyGoalClaimed;
        public static event Action<string> OnChefHatChanged;
        public static event Action<string> OnChefOutfitChanged;
        public static event Action<bool> OnLargeTextChanged;

        public static void RaiseCoinsChanged(int newBalance) => OnCoinsChanged?.Invoke(newBalance);
        public static void RaiseOrderCreated(ActiveOrder order) => OnOrderCreated?.Invoke(order);
        public static void RaiseOrderSelected(ActiveOrder order) => OnOrderSelected?.Invoke(order);
        public static void RaiseOrderQueueChanged(IReadOnlyList<ActiveOrder> queue) => OnOrderQueueChanged?.Invoke(queue);
        public static void RaiseOrderServed(ActiveOrder order, int coinsAwarded) => OnOrderServed?.Invoke(order, coinsAwarded);
        public static void RaiseHintRequested(string message) => OnHintRequested?.Invoke(message);
        public static void RaisePlateProgressChanged(int currentCount, int requiredCount) => OnPlateProgressChanged?.Invoke(currentCount, requiredCount);
        public static void RaiseIngredientAdded(IngredientData ingredient) => OnIngredientAdded?.Invoke(ingredient);
        public static void RaisePlateCleared() => OnPlateCleared?.Invoke();
        public static void RaiseStationChanged(StationType station) => OnStationChanged?.Invoke(station);
        public static void RaiseSuggestedStationChanged(StationType station) => OnSuggestedStationChanged?.Invoke(station);
        public static void RaiseStationItemReady(string ingredientId) => OnStationItemReady?.Invoke(ingredientId);
        public static void RaiseCustomerServed(CustomerController customer) => OnCustomerServed?.Invoke(customer);
        public static void RaiseLevelStarted(LevelData level) => OnLevelStarted?.Invoke(level);
        public static void RaiseLevelProgressChanged(int served, int target) => OnLevelProgressChanged?.Invoke(served, target);
        public static void RaiseLevelCompleted(LevelData level, int stars, int bonusCoins) => OnLevelCompleted?.Invoke(level, stars, bonusCoins);
        public static void RaiseAchievementUnlocked(AchievementData achievement) => OnAchievementUnlocked?.Invoke(achievement);
        public static void RaiseDailyGoalReady() => OnDailyGoalReady?.Invoke();
        public static void RaiseDailyGoalClaimed() => OnDailyGoalClaimed?.Invoke();
        public static void RaiseChefHatChanged(string hatId) => OnChefHatChanged?.Invoke(hatId);
        public static void RaiseChefOutfitChanged(string outfitId) => OnChefOutfitChanged?.Invoke(outfitId);
        public static void RaiseLargeTextChanged(bool enabled) => OnLargeTextChanged?.Invoke(enabled);

        public static void ClearAllListeners()
        {
            OnCoinsChanged = null;
            OnOrderCreated = null;
            OnOrderSelected = null;
            OnOrderQueueChanged = null;
            OnOrderServed = null;
            OnHintRequested = null;
            OnPlateProgressChanged = null;
            OnIngredientAdded = null;
            OnPlateCleared = null;
            OnStationChanged = null;
            OnSuggestedStationChanged = null;
            OnStationItemReady = null;
            OnCustomerServed = null;
            OnLevelStarted = null;
            OnLevelProgressChanged = null;
            OnLevelCompleted = null;
            OnAchievementUnlocked = null;
            OnDailyGoalReady = null;
            OnDailyGoalClaimed = null;
            OnChefHatChanged = null;
            OnChefOutfitChanged = null;
            OnLargeTextChanged = null;
        }
    }
}
