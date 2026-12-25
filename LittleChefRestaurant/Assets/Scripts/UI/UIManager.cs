using UnityEngine;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Coordinates UI widgets inside the Restaurant scene without bloating GameManager.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameplayHUD gameplayHUD;

        public void ShowFriendlyHint(string message)
        {
            if (gameplayHUD != null)
            {
                gameplayHUD.ShowHint(message);
            }
        }
    }
}
