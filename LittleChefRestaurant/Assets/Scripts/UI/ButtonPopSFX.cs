using LittleChefRestaurant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Plays the gentle bubbly pop SFX whenever a UI button is tapped.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ButtonPopSFX : MonoBehaviour
    {
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(PlayPop);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(PlayPop);
            }
        }

        private void PlayPop()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPop();
            }
        }
    }
}
