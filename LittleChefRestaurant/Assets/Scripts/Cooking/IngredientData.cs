using LittleChefRestaurant.Core;
using UnityEngine;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Data-driven definition for a single cooking ingredient.
    /// </summary>
    [CreateAssetMenu(menuName = "Little Chef/Ingredient Data", fileName = "Ingredient_")]
    public class IngredientData : ScriptableObject
    {
        public string ingredientId;
        public string displayName;
        public IngredientCategory category;
        public StationType requiredPrepStation = StationType.None;
        public bool requiresCooking;
        public Sprite trayIconSprite;
        public Sprite assemblySprite;
        public float stackHeightOffset = 28f;
        public Color fallbackTint = Color.white;
    }
}
