using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// TEMPORARY QA / TESTING MOD MENU.
    /// Runtime-guarded with Application.isEditor || Debug.isDebugBuild so it stays hidden in release builds.
    /// Remove cleanly anytime via: Little Chef/Tools: Remove Test Mod Menu (Before Release).
    /// </summary>
    public class TestModMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text statusText;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private KitchenController kitchenController;
        [SerializeField] private Button closeButton;

        [Header("QA Action Buttons")]
        [SerializeField] private Button add100CoinsBtn;
        [SerializeField] private Button add500CoinsBtn;
        [SerializeField] private Button setZeroCoinsBtn;
        [SerializeField] private Button instantFinishStationsBtn;
        [SerializeField] private Button prevLevelBtn;
        [SerializeField] private Button nextLevelBtn;
        [SerializeField] private Button resetSaveBtn;

        private bool listenersBound;
        private bool isOpen;

        private void Awake()
        {
            if (!Application.isEditor && !Debug.isDebugBuild)
            {
                gameObject.SetActive(false);
                return;
            }

            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (closeButton != null) closeButton.onClick.AddListener(Hide);
            if (add100CoinsBtn != null) add100CoinsBtn.onClick.AddListener(() => AddCoins(100));
            if (add500CoinsBtn != null) add500CoinsBtn.onClick.AddListener(() => AddCoins(500));
            if (setZeroCoinsBtn != null) setZeroCoinsBtn.onClick.AddListener(SetCoinsToZero);
            if (instantFinishStationsBtn != null) instantFinishStationsBtn.onClick.AddListener(ForceStationsReady);
            if (prevLevelBtn != null) prevLevelBtn.onClick.AddListener(() => JumpLevel(-1));
            if (nextLevelBtn != null) nextLevelBtn.onClick.AddListener(() => JumpLevel(1));
            if (resetSaveBtn != null) resetSaveBtn.onClick.AddListener(ResetAllSave);
        }

        public void Open()
        {
            if (!Application.isEditor && !Debug.isDebugBuild) return;
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            SetStatus($"QA Active  •  Gold Coins: {(economyManager != null ? economyManager.Coins : 0)}");
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void AddCoins(int amount)
        {
            if (economyManager == null) return;
            economyManager.AddCoins(amount);
            SetStatus($"Added +{amount} Gold Coins! Total: {economyManager.Coins}");
        }

        private void SetCoinsToZero()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm != null && sm.Data != null)
            {
                sm.Data.coins = 0;
                sm.Save();
            }

            if (economyManager != null)
            {
                economyManager.NotifyCurrentBalance();
            }
            SetStatus("Coins set to 0 (great for testing insufficient-coin block!).");
        }

        private void ForceStationsReady()
        {
            StationController[] stations = FindObjectsByType<StationController>(FindObjectsInactive.Include);
            int count = 0;
            foreach (StationController s in stations)
            {
                if (s == null) continue;
                s.SendMessage("CompleteItem", SendMessageOptions.DontRequireReceiver);
                count++;
            }
            SetStatus($"Marked {count} cooking stations READY!");
        }

        private void JumpLevel(int delta)
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm == null || sm.Data == null || levelManager == null) return;
            int nextIdx = Mathf.Clamp(sm.Data.currentLevelIndex + delta, 0, 29);
            levelManager.StartLevel(nextIdx);
            SetStatus($"Jumped to Level {nextIdx + 1}!");
        }

        private void ResetAllSave()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm != null) sm.ResetAllProgress();
            if (economyManager != null) economyManager.NotifyCurrentBalance();
            if (upgradeManager != null) upgradeManager.ApplyAllSavedUpgrades();
            if (levelManager != null) levelManager.StartLevel(0);
            SetStatus("Save wiped! Restarted cleanly at Level 1 (0 coins).");
        }

        private void SetStatus(string msg)
        {
            if (statusText != null) statusText.text = msg;
            GameEvents.RaiseHintRequested($"[DEV] {msg}");
        }
    }
}
