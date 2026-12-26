using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.Economy
{
    /// <summary>
    /// Manages Decoration Mode with live scene preview, safe Confirm (deducts coins & saves),
    /// and Cancel (reverts completely with 0 coins spent!).
    /// </summary>
    public class DecorationManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private AchievementManager achievementManager;

        [Header("Scene Visual Targets")]
        [SerializeField] private Image wallBackgroundImage;
        [SerializeField] private Image kitchenCounterImage;
        [SerializeField] private Image decorPlantLeft;
        [SerializeField] private Image decorPlantRight;
        [SerializeField] private Image decorLightStrip;
        [SerializeField] private Text restaurantSignText;

        [Header("All Available Decorations")]
        [SerializeField] private List<DecorationData> allDecorations = new List<DecorationData>();

        private readonly Dictionary<DecorationSlot, DecorationData> equippedSnapshot = new Dictionary<DecorationSlot, DecorationData>();
        private readonly Dictionary<DecorationSlot, DecorationData> previewSelections = new Dictionary<DecorationSlot, DecorationData>();

        public IReadOnlyList<DecorationData> AllDecorations => allDecorations;
        public bool IsPreviewing { get; private set; }

        private void Start()
        {
            LoadEquippedFromSave();
            ApplyDictionary(equippedSnapshot);
        }

        public bool IsOwned(DecorationData data)
        {
            if (data == null) return false;
            if (data.isDefaultOwned || data.coinPrice <= 0) return true;
            SaveManager sm = SaveManager.EnsureInstance();
            return sm != null && sm.Data != null && sm.Data.ownedDecorationIds.Contains(data.decorationId);
        }

        public bool IsSelectedInPreview(DecorationData data)
        {
            if (data == null) return false;
            return previewSelections.TryGetValue(data.slot, out DecorationData sel) && sel == data;
        }

        public void EnterPreviewMode()
        {
            LoadEquippedFromSave();
            previewSelections.Clear();
            foreach (var kvp in equippedSnapshot)
            {
                previewSelections[kvp.Key] = kvp.Value;
            }

            IsPreviewing = true;
            ApplyDictionary(previewSelections);
        }

        public void PreviewDecoration(DecorationData data)
        {
            if (data == null) return;
            previewSelections[data.slot] = data;
            ApplyDictionary(previewSelections);
        }

        public int GetPendingCost()
        {
            int total = 0;
            foreach (var kvp in previewSelections)
            {
                DecorationData item = kvp.Value;
                if (item != null && !IsOwned(item))
                {
                    total += Mathf.Max(0, item.coinPrice);
                }
            }
            return total;
        }

        public bool TryConfirmPreview(out string feedbackMessage)
        {
            int cost = GetPendingCost();
            if (cost > 0 && (economyManager == null || !economyManager.TrySpendCoins(cost)))
            {
                int need = Mathf.Max(0, cost - (economyManager != null ? economyManager.Coins : 0));
                feedbackMessage = $"Need {need} more Gold Coins! Nothing was spent.";
                if (AudioManager.Instance != null) AudioManager.Instance.PlayHintSoft();
                return false;
            }

            SaveManager sm = SaveManager.EnsureInstance();
            bool appliedAnyNew = false;

            equippedSnapshot.Clear();
            sm.Data.equippedDecorations.Clear();

            foreach (var kvp in previewSelections)
            {
                DecorationData item = kvp.Value;
                if (item == null) continue;

                if (!IsOwned(item))
                {
                    sm.Data.ownedDecorationIds.Add(item.decorationId);
                    appliedAnyNew = true;
                }

                equippedSnapshot[kvp.Key] = item;
                sm.Data.equippedDecorations.Add(new DecorationSelection(kvp.Key.ToString(), item.decorationId));
            }

            if (appliedAnyNew)
            {
                sm.Data.totalDecorationsApplied++;
            }

            sm.Save();
            IsPreviewing = false;
            ApplyDictionary(equippedSnapshot);

            if (achievementManager != null && appliedAnyNew)
            {
                achievementManager.EvaluateAll();
            }

            if (AudioManager.Instance != null)
            {
                if (appliedAnyNew) AudioManager.Instance.PlayUnlock();
                else AudioManager.Instance.PlayPop();
            }

            feedbackMessage = cost > 0
                ? $"Decorations saved! (-{cost} Gold Coins)"
                : "Decorations updated!";
            GameEvents.RaiseHintRequested(feedbackMessage);
            return true;
        }

        public void CancelPreview()
        {
            previewSelections.Clear();
            IsPreviewing = false;
            ApplyDictionary(equippedSnapshot);
            GameEvents.RaiseHintRequested("Preview cancelled — 0 Gold Coins spent!");
        }

        private void LoadEquippedFromSave()
        {
            equippedSnapshot.Clear();
            SaveManager sm = SaveManager.EnsureInstance();
            if (sm == null || sm.Data == null) return;

            for (int i = 0; i < sm.Data.equippedDecorations.Count; i++)
            {
                DecorationSelection sel = sm.Data.equippedDecorations[i];
                if (sel == null) continue;
                DecorationData found = allDecorations.Find(d => d != null && d.decorationId == sel.decorationId);
                if (found != null)
                {
                    equippedSnapshot[found.slot] = found;
                }
            }
        }

        private void ApplyDictionary(Dictionary<DecorationSlot, DecorationData> active)
        {
            if (wallBackgroundImage != null)
            {
                wallBackgroundImage.color = active.TryGetValue(DecorationSlot.Wall, out var w) ? w.tintColor : Color.white;
            }

            if (kitchenCounterImage != null)
            {
                kitchenCounterImage.color = active.TryGetValue(DecorationSlot.KitchenLook, out var k) ? k.tintColor : Color.white;
            }

            if (active.TryGetValue(DecorationSlot.Plant, out var p))
            {
                if (decorPlantLeft != null) { decorPlantLeft.gameObject.SetActive(true); decorPlantLeft.color = p.tintColor; }
                if (decorPlantRight != null) { decorPlantRight.gameObject.SetActive(true); decorPlantRight.color = p.tintColor; }
            }
            else
            {
                if (decorPlantLeft != null) decorPlantLeft.gameObject.SetActive(false);
                if (decorPlantRight != null) decorPlantRight.gameObject.SetActive(false);
            }

            if (decorLightStrip != null)
            {
                bool hasLight = active.TryGetValue(DecorationSlot.Light, out var l);
                decorLightStrip.gameObject.SetActive(hasLight);
                if (hasLight) decorLightStrip.color = l.tintColor;
            }

            if (restaurantSignText != null)
            {
                if (active.TryGetValue(DecorationSlot.Sign, out var s))
                {
                    restaurantSignText.text = string.IsNullOrEmpty(s.optionalSignText) ? "Little Chef" : s.optionalSignText;
                    restaurantSignText.color = s.tintColor;
                }
                else
                {
                    restaurantSignText.text = "Little Chef";
                    restaurantSignText.color = new Color(0.29f, 0.18f, 0.10f, 1f);
                }
            }
        }
    }
}
