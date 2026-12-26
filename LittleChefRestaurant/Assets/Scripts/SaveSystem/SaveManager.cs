using System;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LittleChefRestaurant.SaveSystem
{
    /// <summary>
    /// Safe offline JSON SaveManager using Application.persistentDataPath with:
    /// - atomic temp-file swap
    /// - .bak backup fallback
    /// - corrupt/missing file recovery (never crashes!)
    /// </summary>
    [AutoStaticsCleanup]
    public partial class SaveManager : MonoBehaviour
    {
        private const string SaveFileName = "little_chef_save.json";
        private const string BackupFileName = "little_chef_save.json.bak";
        private const string TempFileName = "little_chef_save.json.tmp";

        public static SaveManager Instance { get; private set; }

        public SaveData Data { get; private set; }

        public string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        private string BackupFilePath => Path.Combine(Application.persistentDataPath, BackupFileName);
        private string TempFilePath => Path.Combine(Application.persistentDataPath, TempFileName);

        public static SaveManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            SaveManager existing = FindAnyObjectByType<SaveManager>();
            if (existing != null)
            {
                Instance = existing;
                if (Instance.Data == null) Instance.Load();
                return Instance;
            }

            GameObject go = new GameObject("SaveManager");
            Instance = go.AddComponent<SaveManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public bool HasSavedProgress()
        {
            return Data != null && Data.HasAnyProgress();
        }

        public void Load()
        {
            if (TryReadSaveFile(SaveFilePath, out SaveData loaded))
            {
                Data = loaded;
                return;
            }

            if (TryReadSaveFile(BackupFilePath, out SaveData backup))
            {
                Debug.LogWarning("SaveManager: Main save missing/corrupt; recovered cleanly from .bak backup.");
                Data = backup;
                Save();
                return;
            }

            Data = SaveData.CreateDefault();
            Data.EnsureListSizes(30);
        }

        public void Save()
        {
            if (Data == null)
            {
                Data = SaveData.CreateDefault();
            }

            try
            {
                Data.schemaVersion = Mathf.Max(1, Data.schemaVersion);
                string json = JsonUtility.ToJson(Data, prettyPrint: true);
                string dir = Path.GetDirectoryName(SaveFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Atomic write: temp -> backup previous -> move temp to main.
                File.WriteAllText(TempFilePath, json);
                if (File.Exists(SaveFilePath))
                {
                    File.Copy(SaveFilePath, BackupFilePath, overwrite: true);
                    File.Delete(SaveFilePath);
                }

                File.Move(TempFilePath, SaveFilePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"SaveManager: Failed to write offline save ({ex.Message}).");
            }
        }

        public void ResetAllProgress()
        {
            Data = SaveData.CreateDefault();
            Data.EnsureListSizes(30);
            Save();
        }

        private static bool TryReadSaveFile(string path, out SaveData result)
        {
            result = null;
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return false;

                SaveData parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null || parsed.schemaVersion < 1) return false;

                parsed.coins = Mathf.Max(0, parsed.coins);
                parsed.currentLevelIndex = Mathf.Max(0, parsed.currentLevelIndex);
                parsed.unlockedLevelIndex = Mathf.Max(parsed.currentLevelIndex, parsed.unlockedLevelIndex);
                parsed.EnsureListSizes(30);
                result = parsed;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
