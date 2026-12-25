using System;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Gameplay;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Decoupled event hub so gameplay, economy, and UI systems communicate cleanly.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int> OnCoinsChanged;
        public static event Action<ActiveOrder> OnOrderCreated;
        public static event Action<ActiveOrder, int> OnOrderServed;
        public static event Action<string> OnHintRequested;
        public static event Action<int, int> OnPlateProgressChanged;
        public static event Action<IngredientData> OnIngredientAdded;
        public static event Action OnPlateCleared;

        public static void RaiseCoinsChanged(int newBalance) => OnCoinsChanged?.Invoke(newBalance);
        public static void RaiseOrderCreated(ActiveOrder order) => OnOrderCreated?.Invoke(order);
        public static void RaiseOrderServed(ActiveOrder order, int coinsAwarded) => OnOrderServed?.Invoke(order, coinsAwarded);
        public static void RaiseHintRequested(string message) => OnHintRequested?.Invoke(message);
        public static void RaisePlateProgressChanged(int currentCount, int requiredCount) => OnPlateProgressChanged?.Invoke(currentCount, requiredCount);
        public static void RaiseIngredientAdded(IngredientData ingredient) => OnIngredientAdded?.Invoke(ingredient);
        public static void RaisePlateCleared() => OnPlateCleared?.Invoke();

        public static void ClearAllListeners()
        {
            OnCoinsChanged = null;
            OnOrderCreated = null;
            OnOrderServed = null;
            OnHintRequested = null;
            OnPlateProgressChanged = null;
            OnIngredientAdded = null;
            OnPlateCleared = null;
        }
    }
}
