using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.SaveSystem;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Accessibility helper that makes the Settings "Large Text" toggle visibly enlarge
    /// UI labels across both MainMenu and Restaurant scenes (cached once, zero drift!).
    /// Automatically initializes at runtime so no manual scene wiring is needed.
    /// </summary>
    [AutoStaticsCleanup]
    public partial class LargeTextAccessibilityController : MonoBehaviour
    {
        private const float LargeScale = 1.15f;
        private readonly Dictionary<Text, int> baseFontSizes = new Dictionary<Text, int>();
        private static LargeTextAccessibilityController instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureExists()
        {
            if (instance != null) return;
            GameObject go = new GameObject("LargeTextAccessibilityController");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<LargeTextAccessibilityController>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            GameEvents.OnLargeTextChanged += ApplyToActiveScene;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            GameEvents.OnLargeTextChanged -= ApplyToActiveScene;
        }

        private void Start()
        {
            ApplyCurrentSetting();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            baseFontSizes.Clear();
            ApplyCurrentSetting();
        }

        public void ApplyCurrentSetting()
        {
            SaveData d = SaveManager.EnsureInstance().Data;
            bool large = d != null && d.largeTextEnabled;
            ApplyToActiveScene(large);
        }

        private void ApplyToActiveScene(bool large)
        {
            Text[] allTexts = FindObjectsByType<Text>(FindObjectsInactive.Include);
            for (int i = 0; i < allTexts.Length; i++)
            {
                Text txt = allTexts[i];
                if (txt == null) continue;
                if (!baseFontSizes.TryGetValue(txt, out int baseSize))
                {
                    baseSize = txt.fontSize;
                    baseFontSizes[txt] = baseSize;
                }

                int targetSize = large ? Mathf.Min(baseSize + 5, Mathf.RoundToInt(baseSize * LargeScale)) : baseSize;
                if (txt.fontSize != targetSize)
                {
                    txt.fontSize = targetSize;
                }
            }
        }
    }
}
