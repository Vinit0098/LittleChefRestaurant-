using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    /// <summary>
    /// Manages buying (Gold Coins ONLY) and equipping cute & epic Chef Hats and Outfits
    /// (5 x 5 = 25 mix-and-match combos!), persisted offline via SaveManager.
    /// </summary>
    public class ChefHatManager : MonoBehaviour
    {
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private List<ChefHatData> allHats = new List<ChefHatData>();
        [SerializeField] private List<ChefOutfitData> allOutfits = new List<ChefOutfitData>();

        public IReadOnlyList<ChefHatData> AllHats => allHats;
        public IReadOnlyList<ChefOutfitData> AllOutfits => allOutfits;

        public string EquippedHatId
        {
            get
            {
                SaveData d = SaveManager.EnsureInstance().Data;
                if (d == null || string.IsNullOrEmpty(d.equippedChefHatId)) return "hat_classic";
                return d.equippedChefHatId;
            }
        }

        public string EquippedOutfitId
        {
            get
            {
                SaveData d = SaveManager.EnsureInstance().Data;
                if (d == null || string.IsNullOrEmpty(d.equippedChefOutfitId)) return "outfit_classic";
                return d.equippedChefOutfitId;
            }
        }

        private void Start()
        {
            EnsureDefaultsOwned();
            GameEvents.RaiseChefHatChanged(EquippedHatId);
            GameEvents.RaiseChefOutfitChanged(EquippedOutfitId);
        }

        private void EnsureDefaultsOwned()
        {
            SaveData d = SaveManager.EnsureInstance().Data;
            if (d == null) return;
            if (d.ownedChefHatIds == null) d.ownedChefHatIds = new List<string>();
            if (!d.ownedChefHatIds.Contains("hat_classic")) d.ownedChefHatIds.Add("hat_classic");
            if (string.IsNullOrEmpty(d.equippedChefHatId)) d.equippedChefHatId = "hat_classic";

            if (d.ownedChefOutfitIds == null) d.ownedChefOutfitIds = new List<string>();
            if (!d.ownedChefOutfitIds.Contains("outfit_classic")) d.ownedChefOutfitIds.Add("outfit_classic");
            if (string.IsNullOrEmpty(d.equippedChefOutfitId)) d.equippedChefOutfitId = "outfit_classic";
        }

        // --- HATS ---
        public bool IsOwned(ChefHatData hat)
        {
            if (hat == null) return false;
            if (hat.isDefaultFree || hat.coinCost <= 0) return true;
            SaveData d = SaveManager.EnsureInstance().Data;
            return d != null && d.ownedChefHatIds != null && d.ownedChefHatIds.Contains(hat.hatId);
        }

        public bool IsEquipped(ChefHatData hat) => hat != null && EquippedHatId == hat.hatId;

        public ChefHatData GetEquippedHatData()
        {
            string id = EquippedHatId;
            for (int i = 0; i < allHats.Count; i++)
                if (allHats[i] != null && allHats[i].hatId == id) return allHats[i];
            return allHats.Count > 0 ? allHats[0] : null;
        }

        public bool TryBuyOrEquip(ChefHatData hat, out string message)
        {
            if (hat == null) { message = "Hat not found."; return false; }
            EnsureDefaultsOwned();
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;

            if (IsEquipped(hat)) { message = $"Already wearing {hat.displayName}!"; return true; }

            if (!IsOwned(hat))
            {
                if (economyManager == null || !economyManager.TrySpendCoins(hat.coinCost))
                {
                    int current = economyManager != null ? economyManager.Coins : (d != null ? d.coins : 0);
                    message = $"Need {hat.coinCost} Coins (you have {current}). Keep cooking!";
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayHintSoft();
                    return false;
                }
                if (!d.ownedChefHatIds.Contains(hat.hatId)) d.ownedChefHatIds.Add(hat.hatId);
                d.equippedChefHatId = hat.hatId;
                sm.Save();
                if (AudioManager.Instance != null) AudioManager.Instance.PlayUnlock();
                GameEvents.RaiseChefHatChanged(hat.hatId);
                message = $"Unlocked & wearing {hat.displayName}!";
                return true;
            }

            d.equippedChefHatId = hat.hatId;
            sm.Save();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayPop();
            GameEvents.RaiseChefHatChanged(hat.hatId);
            message = $"Now wearing {hat.displayName}!";
            return true;
        }

        // --- OUTFITS ---
        public bool IsOutfitOwned(ChefOutfitData outfit)
        {
            if (outfit == null) return false;
            if (outfit.isDefaultFree || outfit.coinCost <= 0) return true;
            SaveData d = SaveManager.EnsureInstance().Data;
            return d != null && d.ownedChefOutfitIds != null && d.ownedChefOutfitIds.Contains(outfit.outfitId);
        }

        public bool IsOutfitEquipped(ChefOutfitData outfit) => outfit != null && EquippedOutfitId == outfit.outfitId;

        public ChefOutfitData GetEquippedOutfitData()
        {
            string id = EquippedOutfitId;
            for (int i = 0; i < allOutfits.Count; i++)
                if (allOutfits[i] != null && allOutfits[i].outfitId == id) return allOutfits[i];
            return allOutfits.Count > 0 ? allOutfits[0] : null;
        }

        public bool TryBuyOrEquipOutfit(ChefOutfitData outfit, out string message)
        {
            if (outfit == null) { message = "Outfit not found."; return false; }
            EnsureDefaultsOwned();
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;

            if (IsOutfitEquipped(outfit)) { message = $"Already wearing {outfit.displayName}!"; return true; }

            if (!IsOutfitOwned(outfit))
            {
                if (economyManager == null || !economyManager.TrySpendCoins(outfit.coinCost))
                {
                    int current = economyManager != null ? economyManager.Coins : (d != null ? d.coins : 0);
                    message = $"Need {outfit.coinCost} Coins (you have {current}). Keep cooking!";
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayHintSoft();
                    return false;
                }
                if (!d.ownedChefOutfitIds.Contains(outfit.outfitId)) d.ownedChefOutfitIds.Add(outfit.outfitId);
                d.equippedChefOutfitId = outfit.outfitId;
                sm.Save();
                if (AudioManager.Instance != null) AudioManager.Instance.PlayUnlock();
                GameEvents.RaiseChefOutfitChanged(outfit.outfitId);
                message = $"Unlocked & wearing {outfit.displayName}!";
                return true;
            }

            d.equippedChefOutfitId = outfit.outfitId;
            sm.Save();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayPop();
            GameEvents.RaiseChefOutfitChanged(outfit.outfitId);
            message = $"Now wearing {outfit.displayName}!";
            return true;
        }
    }
}
