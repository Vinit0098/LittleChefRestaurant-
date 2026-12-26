using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Economy
{
    /// <summary>
    /// Manages Version 1.0 upgrades ONLY (OVERRIDE 3):
    /// Better Stove (faster cooking), More Tables (extra seat + patience), Better Counter (tip bonus + look).
    /// Blocks purchases safely if Gold Coins are insufficient and saves immediately.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private CustomerManager customerManager;

        [Header("Visual & Mechanical Targets")]
        [SerializeField] private List<StationController> stoveStations = new List<StationController>();
        [SerializeField] private Image counterImage;
        [SerializeField] private SeatController bonusSeat;

        [Header("Upgrade Definitions (ONLY 3)")]
        [SerializeField] private List<UpgradeData> upgrades = new List<UpgradeData>();

        private static readonly Color CounterStarter = Color.white;
        private static readonly Color CounterLv1 = new Color(0.95f, 0.98f, 1f, 1f);
        private static readonly Color CounterLv2 = new Color(1f, 0.94f, 0.72f, 1f);

        public IReadOnlyList<UpgradeData> Upgrades => upgrades;

        private void Start()
        {
            ApplyAllSavedUpgrades();
        }

        public int GetCurrentLevel(UpgradeType type)
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm == null || sm.Data == null) return 0;

            return type switch
            {
                UpgradeType.BetterStove => sm.Data.betterStoveLevel,
                UpgradeType.MoreTables => sm.Data.moreTablesLevel,
                UpgradeType.BetterCounter => sm.Data.betterCounterLevel,
                _ => 0
            };
        }

        public int GetNextPrice(UpgradeData data)
        {
            if (data == null || data.levelPrices == null) return -1;
            int current = GetCurrentLevel(data.upgradeType);
            if (current >= data.maxLevel || current >= data.levelPrices.Length) return -1;
            return data.levelPrices[current];
        }

        public bool TryPurchaseUpgrade(UpgradeData data, out string feedbackMessage)
        {
            if (data == null)
            {
                feedbackMessage = "Upgrade unavailable.";
                return false;
            }

            int current = GetCurrentLevel(data.upgradeType);
            if (current >= data.maxLevel)
            {
                feedbackMessage = $"{data.displayName} is already MAX level!";
                return false;
            }

            int price = GetNextPrice(data);
            if (price < 0 || economyManager == null || !economyManager.TrySpendCoins(price))
            {
                int needed = Mathf.Max(0, price - (economyManager != null ? economyManager.Coins : 0));
                feedbackMessage = $"Need {needed} more Gold Coins for {data.displayName}!";
                if (AudioManager.Instance != null) AudioManager.Instance.PlayHintSoft();
                return false;
            }

            SaveManager sm = SaveManager.EnsureInstance();
            switch (data.upgradeType)
            {
                case UpgradeType.BetterStove:
                    sm.Data.betterStoveLevel = current + 1;
                    break;
                case UpgradeType.MoreTables:
                    sm.Data.moreTablesLevel = current + 1;
                    break;
                case UpgradeType.BetterCounter:
                    sm.Data.betterCounterLevel = current + 1;
                    break;
            }

            sm.Save();
            ApplyAllSavedUpgrades();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUnlock();
            feedbackMessage = $"Upgraded {data.displayName} to Level {current + 1}!";
            GameEvents.RaiseHintRequested(feedbackMessage);
            return true;
        }

        public void ApplyAllSavedUpgrades()
        {
            int stoveLv = GetCurrentLevel(UpgradeType.BetterStove);
            int tableLv = GetCurrentLevel(UpgradeType.MoreTables);
            int counterLv = GetCurrentLevel(UpgradeType.BetterCounter);

            // 1. Better Stove -> noticeably faster sizzle/cook speed!
            float cookMult = stoveLv == 0 ? 1.0f : (stoveLv == 1 ? 1.45f : 2.10f);
            for (int i = 0; i < stoveStations.Count; i++)
            {
                if (stoveStations[i] != null)
                {
                    stoveStations[i].SetCookSpeedMultiplier(cookMult);
                }
            }

            // 2. More Tables -> unlocks extra seat & gives gentler customer patience!
            if (bonusSeat != null)
            {
                // Keep all 3 seats usable; Lv 1+ visibly ensures Seat 3 + extra patience bonus!
                bonusSeat.SetUnlocked(true);
            }

            float extraPatience = tableLv == 0 ? 0f : (tableLv == 1 ? 20f : 40f);
            int extraTip = counterLv == 0 ? 0 : (counterLv == 1 ? 3 : 6);

            if (orderManager != null)
            {
                orderManager.SetUpgradeBonuses(extraTip, extraPatience);
            }

            // 3. Better Counter -> visible counter finish upgrade + extra coin tips!
            if (counterImage != null)
            {
                counterImage.color = counterLv == 0 ? CounterStarter : (counterLv == 1 ? CounterLv1 : CounterLv2);
            }
        }
    }
}
