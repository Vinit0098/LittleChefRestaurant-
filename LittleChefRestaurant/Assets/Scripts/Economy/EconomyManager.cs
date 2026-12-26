using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.Economy
{
    /// <summary>
    /// Single source of truth for Gold Coins (Version 1.0 uses Gold Coins ONLY; zero gems).
    /// Syncs automatically with offline SaveManager.
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        [SerializeField] private int coins;

        public int Coins => coins;

        private void Awake()
        {
            LoadFromSave();
        }

        public void LoadFromSave()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm != null && sm.Data != null)
            {
                coins = Mathf.Max(0, sm.Data.coins);
            }
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            coins += amount;
            SyncToSave();
            GameEvents.RaiseCoinsChanged(coins);
        }

        public bool CanAfford(int cost)
        {
            return cost >= 0 && coins >= cost;
        }

        public bool TrySpendCoins(int cost)
        {
            if (!CanAfford(cost))
            {
                return false;
            }

            coins -= cost;
            SyncToSave();
            GameEvents.RaiseCoinsChanged(coins);
            return true;
        }

        public void NotifyCurrentBalance()
        {
            LoadFromSave();
            GameEvents.RaiseCoinsChanged(coins);
        }

        private void SyncToSave()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm != null && sm.Data != null)
            {
                sm.Data.coins = coins;
                sm.Save();
            }
        }
    }
}
