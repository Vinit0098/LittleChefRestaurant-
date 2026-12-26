using System.Collections.Generic;
using LittleChefRestaurant.Core;
using UnityEngine;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Data-driven definition for a dish recipe. Tagged by worldId so Worlds 2-4
    /// (Italian, Dessert, Indian) can be added later without changing core code.
    /// </summary>
    [CreateAssetMenu(menuName = "Little Chef/Recipe Data", fileName = "Recipe_")]
    public class RecipeData : ScriptableObject
    {
        public string recipeId;
        public string worldId = "world_1_starter";
        public string displayName;
        public int baseCoinPrice = 15;
        public bool isCombo;
        public List<IngredientData> requiredSteps = new List<IngredientData>();
        public List<RecipeData> comboSubRecipes = new List<RecipeData>();
        public List<StationType> usedStations = new List<StationType>();
        public Sprite finishedSprite;
        public int unlockLevelNumber = 1;
        [TextArea(2, 4)]
        public string friendlyDescription;

        public bool HasComboItems => isCombo && comboSubRecipes != null && comboSubRecipes.Count > 0;

        public string GetStepDisplayName(int stepIndex)
        {
            if (requiredSteps == null || stepIndex < 0 || stepIndex >= requiredSteps.Count)
            {
                return string.Empty;
            }

            IngredientData step = requiredSteps[stepIndex];
            return step != null ? step.displayName : string.Empty;
        }
    }
}
