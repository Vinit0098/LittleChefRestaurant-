using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.SaveSystem;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Persistent Music & SFX player synced with SaveData toggles.
    /// Automatically reacts to GameEvents for cheerful, gentle audio feedback.
    /// </summary>
    [AutoStaticsCleanup]
    public partial class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip bgmLoop;
        [SerializeField] private AudioClip sfxButtonPop;
        [SerializeField] private AudioClip sfxDoorbell;
        [SerializeField] private AudioClip sfxReadyChime;
        [SerializeField] private AudioClip sfxCoin;
        [SerializeField] private AudioClip sfxHintSoft;
        [SerializeField] private AudioClip sfxVictory;
        [SerializeField] private AudioClip sfxUnlock;
        [SerializeField] private AudioClip sfxSizzle;

        public bool IsMusicEnabled => SaveManager.EnsureInstance().Data.musicEnabled;
        public bool IsSfxEnabled => SaveManager.EnsureInstance().Data.sfxEnabled;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource != null)
            {
                musicSource.loop = true;
                musicSource.volume = 0.28f;
                if (bgmLoop != null) musicSource.clip = bgmLoop;
            }

            if (sfxSource != null)
            {
                sfxSource.volume = 0.65f;
            }

            ApplySettings();
        }

        private void OnEnable()
        {
            GameEvents.OnOrderCreated += HandleOrderCreated;
            GameEvents.OnIngredientAdded += HandleIngredientAdded;
            GameEvents.OnOrderServed += HandleOrderServed;
            GameEvents.OnStationItemReady += HandleStationReady;
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
            GameEvents.OnAchievementUnlocked += HandleAchievementUnlocked;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderCreated -= HandleOrderCreated;
            GameEvents.OnIngredientAdded -= HandleIngredientAdded;
            GameEvents.OnOrderServed -= HandleOrderServed;
            GameEvents.OnStationItemReady -= HandleStationReady;
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
            GameEvents.OnAchievementUnlocked -= HandleAchievementUnlocked;
        }

        public void ApplySettings()
        {
            if (musicSource != null)
            {
                bool musicOn = IsMusicEnabled;
                musicSource.mute = !musicOn;
                if (musicOn && musicSource.clip != null && !musicSource.isPlaying)
                {
                    musicSource.Play();
                }
            }

            if (sfxSource != null)
            {
                sfxSource.mute = !IsSfxEnabled;
            }
        }

        public void ToggleMusic()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            sm.Data.musicEnabled = !sm.Data.musicEnabled;
            sm.Save();
            ApplySettings();
        }

        public void ToggleSfx()
        {
            SaveManager sm = SaveManager.EnsureInstance();
            sm.Data.sfxEnabled = !sm.Data.sfxEnabled;
            sm.Save();
            ApplySettings();
            if (sm.Data.sfxEnabled) PlayPop();
        }

        public void PlayPop() => PlayClip(sfxButtonPop);
        public void PlayDoorbell() => PlayClip(sfxDoorbell);
        public void PlayReadyChime() => PlayClip(sfxReadyChime);
        public void PlayCoin() => PlayClip(sfxCoin);
        public void PlayHintSoft() => PlayClip(sfxHintSoft);
        public void PlayVictory() => PlayClip(sfxVictory);
        public void PlayUnlock() => PlayClip(sfxUnlock);
        public void PlaySizzle() => PlayClip(sfxSizzle);

        private void PlayClip(AudioClip clip)
        {
            if (clip == null || sfxSource == null || !IsSfxEnabled) return;
            sfxSource.PlayOneShot(clip);
        }

        private void HandleOrderCreated(ActiveOrder order) => PlayDoorbell();
        private void HandleIngredientAdded(LittleChefRestaurant.Cooking.IngredientData ing) => PlayPop();
        private void HandleOrderServed(ActiveOrder order, int coins) => PlayCoin();
        private void HandleStationReady(string id) => PlayReadyChime();
        private void HandleLevelCompleted(LevelData lv, int stars, int bonus) => PlayVictory();
        private void HandleAchievementUnlocked(AchievementData ach) => PlayUnlock();
    }
}
