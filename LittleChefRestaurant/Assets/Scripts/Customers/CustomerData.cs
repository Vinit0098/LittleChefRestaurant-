using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using UnityEngine;

namespace LittleChefRestaurant.Customers
{
    /// <summary>
    /// Data-driven definition for an animal customer.
    /// </summary>
    [CreateAssetMenu(menuName = "Little Chef/Customer Data", fileName = "Customer_")]
    public class CustomerData : ScriptableObject
    {
        public string customerId;
        public string displayName;
        public Sprite idleSprite;
        public Sprite happySprite;
        public Sprite waitingSprite;
        public float basePatienceSeconds = 90f;
        public List<RecipeData> preferredRecipes = new List<RecipeData>();
        public Color bubbleTintColor = new Color(1f, 0.98f, 0.91f, 1f);
    }
}
