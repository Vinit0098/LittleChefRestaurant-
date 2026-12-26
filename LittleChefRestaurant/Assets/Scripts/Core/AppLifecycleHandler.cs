using LittleChefRestaurant.SaveSystem;
using UnityEngine;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Safely pauses gameplay timers and auto-saves when the Android app is paused/backgrounded
    /// or closed mid-cooking, keeping the assembled plate and active orders intact on resume.
    /// </summary>
    public class AppLifecycleHandler : MonoBehaviour
    {
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                Time.timeScale = 0f;
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.Save();
                }
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        private void OnApplicationQuit()
        {
            Time.timeScale = 1f;
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.Save();
            }
        }
    }
}
