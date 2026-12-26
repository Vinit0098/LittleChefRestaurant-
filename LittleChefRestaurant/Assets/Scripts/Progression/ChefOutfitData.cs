using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Data-driven Chef Outfit cosmetic (Gold Coins ONLY, zero gems, 100% offline).
    /// Mix-and-matches live with any Chef Hat!
    /// </summary>
    [CreateAssetMenu(fileName = "ChefOutfit_", menuName = "Little Chef/Chef Outfit Data")]
    public class ChefOutfitData : ScriptableObject
    {
        public string worldId = "world1";
        public string outfitId;
        public string displayName;
        public string description;
        public int coinCost;
        public bool isDefaultFree;
        public Sprite outfitLayerSprite;  // Torso-only transparent layer (for live mix-and-match!)
        public Sprite previewChefSprite;  // Full Chef wearing this outfit (for card preview)
    }
}
