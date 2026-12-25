using UnityEngine.SceneManagement;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Centralized scene transition helper keeping scene names consistent across Version 1.0.
    /// </summary>
    public static class SceneLoader
    {
        public const string MainMenuSceneName = "MainMenu";
        public const string RestaurantSceneName = "Restaurant";

        public static void LoadMainMenu()
        {
            GameEvents.ClearAllListeners();
            SceneManager.LoadScene(MainMenuSceneName, LoadSceneMode.Single);
        }

        public static void LoadRestaurant()
        {
            GameEvents.ClearAllListeners();
            SceneManager.LoadScene(RestaurantSceneName, LoadSceneMode.Single);
        }
    }
}
