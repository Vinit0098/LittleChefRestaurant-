using System;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Represents one active customer order with a strict single-payout guard.
    /// </summary>
    [Serializable]
    public class ActiveOrder
    {
        public int orderId;
        public CustomerData customer;
        public RecipeData recipe;
        public int rewardCoins;
        public bool isServed;
        public bool isPaid;

        public ActiveOrder(int orderId, CustomerData customer, RecipeData recipe)
        {
            this.orderId = orderId;
            this.customer = customer;
            this.recipe = recipe;
            this.rewardCoins = recipe != null ? recipe.baseCoinPrice : 0;
            this.isServed = false;
            this.isPaid = false;
        }
    }
}
