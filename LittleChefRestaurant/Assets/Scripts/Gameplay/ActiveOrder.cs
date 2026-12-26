using System;
using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using UnityEngine;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Represents one active customer order in the FIFO queue with forgiving patience
    /// and a strict single-payout guard (isPaid).
    /// </summary>
    [Serializable]
    public class ActiveOrder
    {
        public int orderId;
        public int seatIndex;
        public CustomerData customer;
        public RecipeData recipe;
        public int rewardCoins;
        public float maxPatienceSeconds;
        public float patienceRemaining;
        public bool isServed;
        public bool isPaid;
        public bool leftHappy = true;
        public bool isVip;
        public List<bool> comboItemsDone = new List<bool>();

        public ActiveOrder(int orderId, CustomerData customer, RecipeData recipe, int seatIndex = 0)
        {
            this.orderId = orderId;
            this.seatIndex = seatIndex;
            this.customer = customer;
            this.recipe = recipe;
            this.rewardCoins = recipe != null ? recipe.baseCoinPrice : 0;
            this.maxPatienceSeconds = customer != null && customer.basePatienceSeconds > 0f
                ? customer.basePatienceSeconds
                : 90f;
            this.patienceRemaining = this.maxPatienceSeconds;
            this.isServed = false;
            this.isPaid = false;
            this.leftHappy = true;

            if (recipe != null && recipe.HasComboItems)
            {
                for (int i = 0; i < recipe.comboSubRecipes.Count; i++)
                {
                    comboItemsDone.Add(false);
                }
            }
        }

        public float PatienceRatio =>
            maxPatienceSeconds > 0f ? Mathf.Clamp01(patienceRemaining / maxPatienceSeconds) : 1f;

        public int GetNextIncompleteComboIndex()
        {
            for (int i = 0; i < comboItemsDone.Count; i++)
            {
                if (!comboItemsDone[i]) return i;
            }
            return -1;
        }

        public bool AreAllComboItemsDone()
        {
            if (recipe == null || !recipe.HasComboItems) return false;
            for (int i = 0; i < comboItemsDone.Count; i++)
            {
                if (!comboItemsDone[i]) return false;
            }
            return true;
        }

        public RecipeData GetCurrentActiveSubRecipe()
        {
            if (recipe == null) return null;
            if (!recipe.HasComboItems) return recipe;

            int nextIdx = GetNextIncompleteComboIndex();
            if (nextIdx >= 0 && nextIdx < recipe.comboSubRecipes.Count)
            {
                return recipe.comboSubRecipes[nextIdx];
            }
            return recipe.comboSubRecipes[recipe.comboSubRecipes.Count - 1];
        }
    }
}
