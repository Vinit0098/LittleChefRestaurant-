using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Keeps any 3-layer Chef avatar (Outfit layer + Face base + Hat overlay) synced live
    /// across both MainMenu and Restaurant scenes from SaveData!
    /// Falls back cleanly to single-image hat swap if outfit/hat overlay Images are unassigned.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class ChefHatAvatarSync : MonoBehaviour
    {
        [SerializeField] private List<ChefHatData> hatCatalog = new List<ChefHatData>();
        [SerializeField] private List<ChefOutfitData> outfitCatalog = new List<ChefOutfitData>();
        [SerializeField] private Image outfitLayerImage; // Back layer (parent Image)
        [SerializeField] private Image faceLayerImage;   // Middle layer (Child 0)
        [SerializeField] private Image hatOverlayImage;  // Front layer (Child 1)
        [SerializeField] private Sprite faceBaseSprite;

        private Image targetImage;

        private void Awake()
        {
            targetImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            GameEvents.OnChefHatChanged += HandleHatChanged;
            GameEvents.OnChefOutfitChanged += HandleOutfitChanged;
            ApplyEquippedAll();
        }

        private void OnDisable()
        {
            GameEvents.OnChefHatChanged -= HandleHatChanged;
            GameEvents.OnChefOutfitChanged -= HandleOutfitChanged;
        }

        private void Start()
        {
            ApplyEquippedAll();
        }

        private void HandleHatChanged(string hatId) => ApplyHat(hatId);
        private void HandleOutfitChanged(string outfitId) => ApplyOutfit(outfitId);

        public void ApplyEquippedAll()
        {
            SaveData d = SaveManager.EnsureInstance().Data;
            string hatId = (d != null && !string.IsNullOrEmpty(d.equippedChefHatId)) ? d.equippedChefHatId : "hat_classic";
            string outfitId = (d != null && !string.IsNullOrEmpty(d.equippedChefOutfitId)) ? d.equippedChefOutfitId : "outfit_classic";
            ApplyOutfit(outfitId);
            ApplyHat(hatId);
        }

        private void ApplyOutfit(string outfitId)
        {
            if (outfitLayerImage == null || outfitCatalog == null || outfitCatalog.Count == 0) return;
            EnsureFaceSprite();

            ChefOutfitData match = null;
            for (int i = 0; i < outfitCatalog.Count; i++)
                if (outfitCatalog[i] != null && outfitCatalog[i].outfitId == outfitId) { match = outfitCatalog[i]; break; }
            if (match == null) match = outfitCatalog[0];

            if (match != null && match.outfitLayerSprite != null)
            {
                outfitLayerImage.sprite = match.outfitLayerSprite;
                outfitLayerImage.preserveAspect = true;
                outfitLayerImage.enabled = true;
            }
        }

        private void ApplyHat(string hatId)
        {
            if (targetImage == null) targetImage = GetComponent<Image>();
            if (hatCatalog == null || hatCatalog.Count == 0) return;

            ChefHatData match = null;
            for (int i = 0; i < hatCatalog.Count; i++)
                if (hatCatalog[i] != null && hatCatalog[i].hatId == hatId) { match = hatCatalog[i]; break; }
            if (match == null) match = hatCatalog[0];
            if (match == null) return;

            // 3-layer mix-and-match mode (Outfit -> Face -> Hat)
            if (hatOverlayImage != null && match.hatOverlaySprite != null)
            {
                EnsureFaceSprite();
                hatOverlayImage.sprite = match.hatOverlaySprite;
                hatOverlayImage.preserveAspect = true;
                hatOverlayImage.enabled = true;
                return;
            }

            // Legacy single-sprite fallback
            if (targetImage != null && match.chefSprite != null)
            {
                targetImage.sprite = match.chefSprite;
                targetImage.preserveAspect = true;
            }
        }

        private void EnsureFaceSprite()
        {
            if (faceLayerImage != null && faceBaseSprite != null)
            {
                faceLayerImage.sprite = faceBaseSprite;
                faceLayerImage.preserveAspect = true;
                faceLayerImage.enabled = true;
            }
        }
    }
}
