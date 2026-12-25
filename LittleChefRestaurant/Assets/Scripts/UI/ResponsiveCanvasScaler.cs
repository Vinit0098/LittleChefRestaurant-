using UnityEngine;
using UnityEngine.UI;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Automatically chooses Match Width on tall portrait phones (18:9, 19.5:9, 20:9, 21:9)
    /// and Match Height on wider tablets/windows (3:4, 4:3, 16:10) so UI never clips.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasScaler))]
    public class ResponsiveCanvasScaler : MonoBehaviour
    {
        [SerializeField] private float referenceAspect = 1080f / 1920f;

        private CanvasScaler canvasScaler;
        private Vector2Int lastScreenSize = Vector2Int.zero;

        private void Awake()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            UpdateMatch(force: true);
        }

        private void Update()
        {
            UpdateMatch(force: false);
        }

        private void UpdateMatch(bool force)
        {
            if (canvasScaler == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            Vector2Int size = new Vector2Int(Screen.width, Screen.height);
            if (!force && size == lastScreenSize)
            {
                return;
            }

            lastScreenSize = size;
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

            float currentAspect = (float)Screen.width / Screen.height;
            // Tall phones (narrower than 9:16) match width so buttons never clip sideways.
            // Wider screens/tablets match height so top & bottom rows never clip vertically.
            canvasScaler.matchWidthOrHeight = currentAspect < referenceAspect ? 0f : 1f;
        }
    }
}
