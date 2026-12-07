using System;
using UnityEngine;
using CarRoutePuzzle.Save;
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
#endif

namespace CarRoutePuzzle.Ads
{
    /// <summary>
    /// Reusable Google AdMob integration manager.
    /// Supports the official Google Mobile Ads Unity Plugin when GOOGLE_MOBILE_ADS is defined,
    /// and provides a safe, non-blocking fallback so the game remains 100% playable if ads fail or SDK is absent.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        [SerializeField] private AdConfig config;

        public event Action<bool> OnBannerVisibilityChanged;
        public bool IsInitialized { get; private set; }
        public bool IsBannerVisible { get; private set; }

#if GOOGLE_MOBILE_ADS
        private BannerView _bannerView;
        private InterstitialAd _interstitialAd;
        private RewardedAd _rewardedAd;
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize()
        {
            if (IsInitialized) return;
            if (config == null)
            {
                config = Resources.Load<AdConfig>("AdConfig");
            }

#if GOOGLE_MOBILE_ADS
            MobileAds.Initialize(initStatus =>
            {
                IsInitialized = true;
                LoadInterstitialAd();
                LoadRewardedAd();
            });
#else
            IsInitialized = true;
#endif
        }

        public void LoadBannerAd()
        {
            if (!IsInitialized) Initialize();
#if GOOGLE_MOBILE_ADS
            if (config == null) return;
            HideBannerAd();
            string unitId = config.GetBannerUnitId();
            _bannerView = new BannerView(unitId, AdSize.Banner, AdPosition.Bottom);
            _bannerView.OnBannerAdLoaded += () => ShowBannerAd();
            _bannerView.OnBannerAdLoadFailed += error =>
            {
                Debug.LogWarning($"Banner failed to load: {error.GetMessage()}");
            };
            _bannerView.LoadAd(new AdRequest());
#else
            ShowBannerAd();
#endif
        }

        public void ShowBannerAd()
        {
#if GOOGLE_MOBILE_ADS
            _bannerView?.Show();
#endif
            IsBannerVisible = true;
            OnBannerVisibilityChanged?.Invoke(true);
        }

        public void HideBannerAd()
        {
#if GOOGLE_MOBILE_ADS
            if (_bannerView != null)
            {
                _bannerView.Destroy();
                _bannerView = null;
            }
#endif
            IsBannerVisible = false;
            OnBannerVisibilityChanged?.Invoke(false);
        }

        public void LoadInterstitialAd()
        {
            if (!IsInitialized || config == null) return;
#if GOOGLE_MOBILE_ADS
            if (_interstitialAd != null)
            {
                _interstitialAd.Destroy();
                _interstitialAd = null;
            }

            InterstitialAd.Load(config.GetInterstitialUnitId(), new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"Interstitial load failed: {error?.GetMessage()}");
                    return;
                }
                _interstitialAd = ad;
                _interstitialAd.OnAdFullScreenContentClosed += LoadInterstitialAd;
            });
#endif
        }

        public bool ShouldShowInterstitialAfterLevel()
        {
            int interval = config != null ? Mathf.Max(1, config.levelsBetweenInterstitials) : 3;
            return SaveManager.Data.completedLevelsSinceAd >= interval;
        }

        public void ShowInterstitialIfReady(Action onClosed = null)
        {
            if (!ShouldShowInterstitialAfterLevel())
            {
                onClosed?.Invoke();
                return;
            }

            SaveManager.Data.completedLevelsSinceAd = 0;
            SaveManager.Save();

#if GOOGLE_MOBILE_ADS
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                _interstitialAd.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
                _interstitialAd.Show();
                return;
            }
            LoadInterstitialAd();
#endif
            // Graceful fallback when ad isn't loaded or SDK absent
            onClosed?.Invoke();
        }

        public void LoadRewardedAd()
        {
            if (!IsInitialized || config == null) return;
#if GOOGLE_MOBILE_ADS
            if (_rewardedAd != null)
            {
                _rewardedAd.Destroy();
                _rewardedAd = null;
            }

            RewardedAd.Load(config.GetRewardedUnitId(), new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"Rewarded ad load failed: {error?.GetMessage()}");
                    return;
                }
                _rewardedAd = ad;
                _rewardedAd.OnAdFullScreenContentClosed += LoadRewardedAd;
            });
#endif
        }

        public bool IsRewardedAdReady()
        {
#if GOOGLE_MOBILE_ADS
            return _rewardedAd != null && _rewardedAd.CanShowAd();
#else
            return true; // Simulated test ad ready in Editor/development build
#endif
        }

        /// <summary>
        /// Shows a rewarded ad and grants reward ONLY when the SDK reward callback confirms completion.
        /// </summary>
        public void ShowRewardedAd(Action onRewardConfirmed, Action onFailedOrClosed = null)
        {
#if GOOGLE_MOBILE_ADS
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                bool earned = false;
                _rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    if (!earned) onFailedOrClosed?.Invoke();
                };
                _rewardedAd.Show(reward =>
                {
                    earned = true;
                    onRewardConfirmed?.Invoke();
                });
                return;
            }
            LoadRewardedAd();
            onFailedOrClosed?.Invoke();
#else
            // Simulated Google Test Rewarded Ad confirmation in Editor/pre-SDK mode
            Debug.Log("[AdManager Test Mode] Simulated rewarded ad completed.");
            onRewardConfirmed?.Invoke();
#endif
        }

        private void OnDestroy()
        {
            HideBannerAd();
        }
    }
}
