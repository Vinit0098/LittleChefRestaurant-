using System.Collections;
using System.Collections.Generic;
using System.Text;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Level Result Screen with forgiving 1-3 star pop reveal, coins summary,
    /// new recipe unlocks, achievement rewards, and Next Level / Replay / Menu buttons.
    /// </summary>
    public class LevelResultUI : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private Text summaryText;
        [SerializeField] private Text unlockText;
        [SerializeField] private List<Image> starImages = new List<Image>();
        [SerializeField] private Sprite filledStarSprite;
        [SerializeField] private Sprite emptyStarSprite;

        [Header("Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Text nextLevelButtonText;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button menuButton;

        private bool listenersBound;
        private bool hasShownResult;

        private void Awake()
        {
            BindButtonsOnce();
            if (!hasShownResult)
            {
                Hide();
            }
        }

        private void BindButtonsOnce()
        {
            if (listenersBound) return;
            listenersBound = true;
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(HandleNextClicked);
            if (replayButton != null) replayButton.onClick.AddListener(HandleReplayClicked);
            if (menuButton != null) menuButton.onClick.AddListener(HandleMenuClicked);
        }

        private void OnDestroy()
        {
            if (nextLevelButton != null) nextLevelButton.onClick.RemoveListener(HandleNextClicked);
            if (replayButton != null) replayButton.onClick.RemoveListener(HandleReplayClicked);
            if (menuButton != null) menuButton.onClick.RemoveListener(HandleMenuClicked);
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void ShowResult(
            LevelData level,
            int stars,
            int customersServed,
            int totalCoinsEarned,
            int bonusCoins,
            string unlockedRecipeName,
            IReadOnlyList<AchievementData> newAchievements,
            bool hasNextLevel)
        {
            hasShownResult = true;
            BindButtonsOnce();
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);

            if (titleText != null)
            {
                string lvlName = level != null ? $"Level {level.levelNumber}: {level.levelTitle}" : "Level Complete!";
                titleText.text = $"{lvlName}\nComplete!";
            }

            if (summaryText != null)
            {
                summaryText.text =
                    $"Customers Served: {customersServed}\n" +
                    $"Total Coins Earned: +{totalCoinsEarned}\n" +
                    $"(Includes +{bonusCoins} Level Bonus!)";
            }

            if (unlockText != null)
            {
                StringBuilder sb = new StringBuilder();
                if (!string.IsNullOrEmpty(unlockedRecipeName))
                {
                    sb.Append($"New Recipe Unlocked: {unlockedRecipeName}!");
                }

                if (newAchievements != null && newAchievements.Count > 0)
                {
                    if (sb.Length > 0) sb.Append("\n");
                    sb.Append("Achievements: ");
                    for (int i = 0; i < newAchievements.Count; i++)
                    {
                        if (i > 0) sb.Append(", ");
                        sb.Append($"{newAchievements[i].title} (+{newAchievements[i].coinReward})");
                    }
                }

                unlockText.gameObject.SetActive(sb.Length > 0);
                unlockText.text = sb.ToString();
            }

            if (nextLevelButtonText != null)
            {
                nextLevelButtonText.text = hasNextLevel ? "Next Level" : "Play Again";
            }

            StopAllCoroutines();
            if (isActiveAndEnabled)
            {
                StartCoroutine(AnimateStarsRoutine(Mathf.Clamp(stars, 1, 3)));
            }
            else
            {
                int clamped = Mathf.Clamp(stars, 1, 3);
                for (int i = 0; i < starImages.Count; i++)
                {
                    if (starImages[i] == null) continue;
                    starImages[i].sprite = i < clamped ? filledStarSprite : emptyStarSprite;
                    starImages[i].transform.localScale = Vector3.one;
                }
            }
        }

        private IEnumerator AnimateStarsRoutine(int earnedStars)
        {
            bool reduce = SaveSystem.SaveManager.Instance != null &&
                          SaveSystem.SaveManager.Instance.Data != null &&
                          SaveSystem.SaveManager.Instance.Data.reducedMotion;

            for (int i = 0; i < starImages.Count; i++)
            {
                if (starImages[i] == null) continue;
                starImages[i].sprite = emptyStarSprite;
                starImages[i].transform.localScale = Vector3.one;
            }

            for (int i = 0; i < earnedStars && i < starImages.Count; i++)
            {
                if (!reduce) yield return new WaitForSecondsRealtime(0.22f);
                Image star = starImages[i];
                if (star == null) continue;
                star.sprite = filledStarSprite;

                if (!reduce)
                {
                    float elapsed = 0f;
                    const float dur = 0.28f;
                    while (elapsed < dur)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float t = Mathf.Clamp01(elapsed / dur);
                        float s = t < 0.5f ? Mathf.Lerp(0.6f, 1.28f, t / 0.5f) : Mathf.Lerp(1.28f, 1f, (t - 0.5f) / 0.5f);
                        star.transform.localScale = new Vector3(s, s, 1f);
                        yield return null;
                    }
                }

                star.transform.localScale = Vector3.one;
            }
        }

        private void HandleNextClicked()
        {
            if (levelManager != null) levelManager.StartNextLevel();
        }

        private void HandleReplayClicked()
        {
            if (levelManager != null) levelManager.ReplayLevel();
        }

        private void HandleMenuClicked()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}
