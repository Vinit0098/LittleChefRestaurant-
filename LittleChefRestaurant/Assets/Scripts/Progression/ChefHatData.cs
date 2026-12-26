using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Data-driven Chef Hat cosmetic (Gold Coins ONLY, zero gems, 100% offline).
    /// Stores the full pixel-matched Chef sprite wearing the hat for seamless display.
    /// </summary>
    [CreateAssetMenu(fileName = "ChefHat_", menuName = "Little Chef/Chef Hat Data")]
    public class ChefHatData : ScriptableObject
    {
        public string worldId = "world1";
        public string hatId;
        public string displayName;
        public string description;
        public int coinCost;
        public bool isDefaultFree;
        public Sprite chefSprite;       // Full Chef wearing this hat (for card preview)
        public Sprite hatOverlaySprite; // Transparent hat-only layer (for live mix-and-match!)
    }
}
