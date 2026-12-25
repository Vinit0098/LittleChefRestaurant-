using LittleChefRestaurant.Core;
using UnityEngine;

namespace LittleChefRestaurant.Economy
{
    /// <summary>
    /// Single source of truth for Gold Coins (Version 1.0 uses Gold Coins ONLY; zero gems).
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        [SerializeField] private int coins;

        public int Coins => coins;

        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            coins += amount;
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
            GameEvents.RaiseCoinsChanged(coins);
            return true;
        }

        public void NotifyCurrentBalance()
        {
            GameEvents.RaiseCoinsChanged(coins);
        }
    }
}
