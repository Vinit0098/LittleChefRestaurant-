using UnityEngine;

namespace LittleChefRestaurant.Economy
{
    /// <summary>
    /// Version 1.0 Upgrade Scope (OVERRIDE 3):
    /// ONLY Better Stove, More Tables, and Better Counter. NO oven or fridge!
    /// </summary>
    public enum UpgradeType
    {
        BetterStove = 0,
        MoreTables = 1,
        BetterCounter = 2
    }

    [CreateAssetMenu(menuName = "Little Chef/Upgrade Data", fileName = "Upgrade_")]
    public class UpgradeData : ScriptableObject
    {
        public string upgradeId;
        public string displayName;
        public UpgradeType upgradeType;
        public int maxLevel = 2;
        public int[] levelPrices = { 60, 120 };
        public string[] levelEffectDescriptions = { "Level 1 effect", "Level 2 effect" };
        public Sprite iconSprite;
    }
}
