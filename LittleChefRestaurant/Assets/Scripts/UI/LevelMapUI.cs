using System.Collections.Generic;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Interactive 30-Level Map showing earned 1-3 stars on every node so kids can
    /// jump to any unlocked level or replay favorites to chase 3 stars!
    /// </summary>
    public class LevelMapUI : MonoBehaviour
    {
        [System.Serializable]
        public class LevelNodeRefs
        {
            public int levelIndex;
            public Button button;
            public Image bgImage;
            public Text numberText;
            public Text starsText;
        }

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text summaryText;
        [SerializeField] private List<LevelNodeRefs> nodes = new List<LevelNodeRefs>();

        private bool listenersBound;
        private bool isOpen;

        private static readonly Color CompletedColor = new Color(0.24f, 0.72f, 0.34f, 1f);
        private static readonly Color UnlockedColor = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color LockedColor = new Color(0.76f, 0.73f, 0.68f, 1f);

        private void Awake()
        {
            BindOnce();
            if (!isOpen) Hide();
        }

        private void BindOnce()
        {
            if (listenersBound) return;
            listenersBound = true;

            if (closeButton != null) closeButton.onClick.AddListener(Hide);
            for (int i = 0; i < nodes.Count; i++)
            {
                int idx = nodes[i].levelIndex;
                if (nodes[i].button != null)
                {
                    nodes[i].button.onClick.AddListener(() => HandleNodeClicked(idx));
                }
            }
        }

        public void Open()
        {
            isOpen = true;
            BindOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);
            RefreshMap();
        }

        public void Hide()
        {
            isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void RefreshMap()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            SaveData d = sm.Data;
            if (d == null) return;
            d.EnsureListSizes(30);

            int totalStars = 0;
            for (int i = 0; i < nodes.Count; i++)
            {
                LevelNodeRefs n = nodes[i];
                if (n == null) continue;

                int idx = n.levelIndex;
                bool completed = idx < d.levelCompleted.Count && d.levelCompleted[idx];
                bool unlocked = idx <= d.unlockedLevelIndex || idx == 0;
                int stars = idx < d.levelStars.Count ? d.levelStars[idx] : 0;
                totalStars += stars;

                if (n.numberText != null)
                {
                    n.numberText.text = $"{idx + 1}";
                    n.numberText.color = unlocked ? Color.white : new Color(0.42f, 0.37f, 0.32f, 1f);
                }

                if (n.starsText != null)
                {
                    n.starsText.text = completed ? BuildStarString(stars) : (unlocked ? "PLAY" : "LOCKED");
                    n.starsText.color = completed ? new Color(1f, 0.94f, 0.45f, 1f) : (unlocked ? Color.white : new Color(0.48f, 0.44f, 0.40f, 1f));
                }

                if (n.bgImage != null)
                {
                    n.bgImage.color = completed ? CompletedColor : (unlocked ? UnlockedColor : LockedColor);
                }

                if (n.button != null)
                {
                    n.button.interactable = unlocked;
                }
            }

            if (summaryText != null)
            {
                summaryText.text = $"Total Stars Earned: {totalStars} / 90 ★";
            }
        }

        private void HandleNodeClicked(int levelIndex)
        {
            Hide();
            if (levelManager != null)
            {
                levelManager.StartLevel(levelIndex);
            }
        }

        private static string BuildStarString(int stars)
        {
            return stars switch
            {
                3 => "★★★",
                2 => "★★☆",
                1 => "★☆☆",
                _ => "☆☆☆"
            };
        }
    }
}
