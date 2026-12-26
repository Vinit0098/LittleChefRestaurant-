using UnityEngine;

namespace LittleChefRestaurant.Economy
{
    public enum DecorationSlot
    {
        Wall = 0,
        Floor = 1,
        Table = 2,
        Plant = 3,
        Light = 4,
        KitchenLook = 5,
        Sign = 6
    }

    [CreateAssetMenu(menuName = "Little Chef/Decoration Data", fileName = "Decor_")]
    public class DecorationData : ScriptableObject
    {
        public string decorationId;
        public string displayName;
        public DecorationSlot slot;
        public int coinPrice;
        public bool isDefaultOwned;
        public Color tintColor = Color.white;
        public string optionalSignText;
    }
}
