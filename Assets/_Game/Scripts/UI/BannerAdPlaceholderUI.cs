using UnityEngine;
using TMPro;
using CarRoutePuzzle.Ads;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Reserves the dedicated AdMob Banner area at the bottom of GameScene so the board and controls never overlap it.
    /// Displays a clean placeholder banner when running in Editor/test fallback mode.
    /// </summary>
    public class BannerAdPlaceholderUI : MonoBehaviour
    {
        [SerializeField] private GameObject placeholderVisual;
        [SerializeField] private TMP_Text bannerLabel;

        private void Start()
        {
            if (bannerLabel != null)
            {
#if GOOGLE_MOBILE_ADS
                bannerLabel.text = "AdMob Banner";
#elif UNITY_EDITOR || DEVELOPMENT_BUILD
                bannerLabel.text = "Banner ad space (test mode)";
#else
                // Release build without the ads SDK: keep the reserved strip clean instead of showing debug text to players.
                bannerLabel.text = string.Empty;
#endif
            }

            if (AdManager.Instance != null)
            {
                AdManager.Instance.OnBannerVisibilityChanged += HandleVisibility;
            }
        }

        private void OnDestroy()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.OnBannerVisibilityChanged -= HandleVisibility;
            }
        }

        private void HandleVisibility(bool visible)
        {
            if (placeholderVisual != null)
            {
#if GOOGLE_MOBILE_ADS
                // When live AdMob banner overlays the bottom strip, hide the text label so it stays clean
                placeholderVisual.SetActive(false);
#else
                placeholderVisual.SetActive(visible);
#endif
            }
        }
    }
}
