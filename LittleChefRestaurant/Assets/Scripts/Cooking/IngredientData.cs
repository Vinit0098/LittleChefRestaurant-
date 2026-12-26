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

        [Header("Optional Assembly Override (e.g. Drinks)")]
        public bool replacesPreviousLayers;
        public Vector2 customLayerSize = Vector2.zero;
        public float customYOffset;
    }
}
