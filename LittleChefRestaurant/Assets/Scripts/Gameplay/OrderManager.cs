using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using UnityEngine;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Manages the active FIFO customer order queue, forgiving patience ticking,
    /// order selection, and strict single-payout serving (order.isPaid).
    /// </summary>
    public class OrderManager : MonoBehaviour
    {
        [SerializeField] private EconomyManager economyManager;

        private readonly List<ActiveOrder> activeOrders = new List<ActiveOrder>();
        private int nextOrderId = 1;
        private int bonusCoinTipPerOrder;
        private float bonusPatienceSeconds;

        public IReadOnlyList<ActiveOrder> ActiveOrders => activeOrders;
        public ActiveOrder CurrentOrder { get; private set; }

        public void SetUpgradeBonuses(int extraTipCoins, float extraPatience)
        {
            bonusCoinTipPerOrder = Mathf.Max(0, extraTipCoins);
            bonusPatienceSeconds = Mathf.Max(0f, extraPatience);
        }

        private void Update()
        {
            // Gentle, forgiving patience drain for waiting customers (never kicks them out angrily!).
            for (int i = 0; i < activeOrders.Count; i++)
            {
                ActiveOrder order = activeOrders[i];
                if (order == null || order.isServed) continue;

                order.patienceRemaining = Mathf.Max(5f, order.patienceRemaining - Time.deltaTime);
                if (order.patienceRemaining <= order.maxPatienceSeconds * 0.20f)
                {
                    order.leftHappy = false;
                }
            }
        }

        public ActiveOrder CreateOrder(CustomerData customer, RecipeData recipe, int seatIndex = 0, bool isVip = false)
        {
            ActiveOrder order = new ActiveOrder(nextOrderId++, customer, recipe, seatIndex);
            order.rewardCoins += bonusCoinTipPerOrder;
            if (isVip)
            {
                order.isVip = true;
                order.rewardCoins *= 2;
            }
            order.maxPatienceSeconds += bonusPatienceSeconds;
            order.patienceRemaining = order.maxPatienceSeconds;
            activeOrders.Add(order);

            GameEvents.RaiseOrderCreated(order);
            GameEvents.RaiseOrderQueueChanged(activeOrders);

            if (CurrentOrder == null || CurrentOrder.isServed)
            {
                SelectOrder(order);
            }

            return order;
        }

        public void SelectOrder(ActiveOrder order)
        {
            if (order == null || order.isServed || !activeOrders.Contains(order))
            {
                return;
            }

            CurrentOrder = order;
            GameEvents.RaiseOrderSelected(order);
        }

        public void SelectOrderById(int orderId)
        {
            for (int i = 0; i < activeOrders.Count; i++)
            {
                if (activeOrders[i].orderId == orderId && !activeOrders[i].isServed)
                {
                    SelectOrder(activeOrders[i]);
                    return;
                }
            }
        }

        public ActiveOrder GetNextWaitingOrder()
        {
            for (int i = 0; i < activeOrders.Count; i++)
            {
                if (!activeOrders[i].isServed) return activeOrders[i];
            }
            return null;
        }

        /// <summary>
        /// Marks the given order served, removes it from the queue, and awards Gold Coins EXACTLY ONCE.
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

            activeOrders.Remove(order);
            GameEvents.RaiseOrderServed(order, reward);
            GameEvents.RaiseOrderQueueChanged(activeOrders);

            if (CurrentOrder == order)
            {
                CurrentOrder = GetNextWaitingOrder();
                if (CurrentOrder != null)
                {
                    GameEvents.RaiseOrderSelected(CurrentOrder);
                }
            }

            return reward;
        }

        public void ClearAllOrders()
        {
            activeOrders.Clear();
            CurrentOrder = null;
            GameEvents.RaiseOrderQueueChanged(activeOrders);
        }
    }
}
