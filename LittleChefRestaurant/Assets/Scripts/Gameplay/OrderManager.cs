using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using UnityEngine;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Tracks active customer orders and enforces the strict single-payout guarantee.
    /// </summary>
    public class OrderManager : MonoBehaviour
    {
        [SerializeField] private EconomyManager economyManager;

        private int nextOrderId = 1;
        public ActiveOrder CurrentOrder { get; private set; }

        public ActiveOrder CreateOrder(CustomerData customer, RecipeData recipe)
        {
            ActiveOrder order = new ActiveOrder(nextOrderId++, customer, recipe);
            CurrentOrder = order;
            GameEvents.RaiseOrderCreated(order);
            return order;
        }

        /// <summary>
        /// Marks the given order served and awards Gold Coins EXACTLY ONCE.
        /// Returns coins awarded (0 if already served or already paid).
        /// </summary>
        public int TryMarkOrderServedAndPay(ActiveOrder order)
        {
            if (order == null || order.isServed || order.isPaid)
            {
                return 0;
            }

            order.isServed = true;
            order.isPaid = true;

            int reward = Mathf.Max(0, order.rewardCoins);
            if (economyManager != null && reward > 0)
            {
                economyManager.AddCoins(reward);
            }

            GameEvents.RaiseOrderServed(order, reward);
            return reward;
        }
    }
}
