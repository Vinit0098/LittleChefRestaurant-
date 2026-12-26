using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Data-driven definition for one playable level (tagged by worldId for future Worlds 2-4).
    /// </summary>
    [CreateAssetMenu(menuName = "Little Chef/Level Data", fileName = "Level_")]
    public class LevelData : ScriptableObject
    {
        public int levelNumber = 1;
        public string worldId = "world_1_starter";
        public string levelTitle = "First Burger";
        public int targetCustomersToServe = 2;
        public int completionCoinReward = 50;
        public int maxSimultaneousCustomers = 2;
        public bool hasVisualTutorial;

        public List<RecipeData> allowedRecipes = new List<RecipeData>();
        public List<CustomerData> allowedCustomers = new List<CustomerData>();
        public RecipeData unlocksRecipeOnComplete;

        [Range(0f, 1f)] public float twoStarHappyRatio = 0.70f;
        [Range(0f, 1f)] public float threeStarHappyRatio = 0.90f;
    }
}
