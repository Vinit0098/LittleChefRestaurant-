using UnityEngine;

namespace LittleChefRestaurant.UI
{
    /// <summary>
    /// Adjusts a RectTransform to stay inside Screen.safeArea so notches, punch-holes,
    /// rounded corners, and Android gesture bars never cover interactive UI.
    /// Keep full-bleed backgrounds outside this container.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        [Header("Optional Editor Notch Preview")]
        [SerializeField] private bool simulateNotchInEditor;
        [SerializeField] private float simulatedTopInsetPx = 110f;
        [SerializeField] private float simulatedBottomInsetPx = 70f;
        [SerializeField] private float simulatedLeftInsetPx;
        [SerializeField] private float simulatedRightInsetPx;

        private RectTransform targetRect;
        private Rect lastSafeArea = Rect.zero;
        private Vector2Int lastScreenSize = Vector2Int.zero;
        private ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;
        private bool lastSimState;

        private void Awake()
        {
            targetRect = GetComponent<RectTransform>();
            ApplySafeArea(force: true);
        }

        private void OnEnable()
        {
            if (targetRect == null)
            {
                targetRect = GetComponent<RectTransform>();
            }

            ApplySafeArea(force: true);
        }

        private void Update()
        {
            ApplySafeArea(force: false);
        }

        public void ApplySafeArea(bool force)
        {
            if (targetRect == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            Rect safeArea = GetEffectiveSafeArea();
            Vector2Int screenSize = new Vector2Int(Screen.width, Screen.height);
            ScreenOrientation orientation = Screen.orientation;

            if (!force &&
                safeArea == lastSafeArea &&
                screenSize == lastScreenSize &&
                orientation == lastOrientation &&
                simulateNotchInEditor == lastSimState)
            {
                return;
            }

            lastSafeArea = safeArea;
            lastScreenSize = screenSize;
            lastOrientation = orientation;
            lastSimState = simulateNotchInEditor;

            Vector2 anchorMin = new Vector2(
                Mathf.Clamp01(safeArea.xMin / Screen.width),
                Mathf.Clamp01(safeArea.yMin / Screen.height)
            );
            Vector2 anchorMax = new Vector2(
                Mathf.Clamp01(safeArea.xMax / Screen.width),
                Mathf.Clamp01(safeArea.yMax / Screen.height)
            );

            targetRect.anchorMin = anchorMin;
            targetRect.anchorMax = anchorMax;
            targetRect.offsetMin = Vector2.zero;
            targetRect.offsetMax = Vector2.zero;
        }

        private Rect GetEffectiveSafeArea()
        {
#if UNITY_EDITOR
            if (simulateNotchInEditor)
            {
                float scale = Screen.height / 1920f;
                float left = Mathf.Max(0f, simulatedLeftInsetPx * scale);
                float right = Mathf.Max(0f, simulatedRightInsetPx * scale);
                float bottom = Mathf.Max(0f, simulatedBottomInsetPx * scale);
                float top = Mathf.Max(0f, simulatedTopInsetPx * scale);

                float width = Mathf.Max(1f, Screen.width - left - right);
                float height = Mathf.Max(1f, Screen.height - top - bottom);
                return new Rect(left, bottom, width, height);
            }
#endif
            return Screen.safeArea;
        }
    }
}
