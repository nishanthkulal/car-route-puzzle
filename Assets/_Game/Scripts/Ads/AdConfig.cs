using UnityEngine;

namespace CarRoutePuzzle.Ads
{
    /// <summary>
    /// Configurable AdMob App & Ad Unit IDs. Defaults to Google's official test Ad Unit IDs.
    /// Replace production IDs in this asset and disable useTestAds before release.
    /// </summary>
    [CreateAssetMenu(fileName = "AdConfig", menuName = "Car Route Puzzle/AdMob Config", order = 3)]
    public class AdConfig : ScriptableObject
    {
        [Header("Environment")]
        public bool useTestAds = true;
        [Tooltip("Show interstitial ad after every N completed levels.")]
        [Min(1)] public int levelsBetweenInterstitials = 3;

        [Header("Google Official Test IDs")]
        public string testAndroidBannerId = "ca-app-pub-3940256099942544/6300978111";
        public string testAndroidInterstitialId = "ca-app-pub-3940256099942544/1033173712";
        public string testAndroidRewardedId = "ca-app-pub-3940256099942544/5224354917";

        public string testIosBannerId = "ca-app-pub-3940256099942544/2934735716";
        public string testIosInterstitialId = "ca-app-pub-3940256099942544/4411468910";
        public string testIosRewardedId = "ca-app-pub-3940256099942544/1712485313";

        [Header("Production IDs (Set Before Store Release)")]
        public string androidAppId = "ca-app-pub-3940256099942544~3347511713";
        public string iosAppId = "ca-app-pub-3940256099942544~1458002511";

        public string prodAndroidBannerId = "";
        public string prodAndroidInterstitialId = "";
        public string prodAndroidRewardedId = "";

        public string prodIosBannerId = "";
        public string prodIosInterstitialId = "";
        public string prodIosRewardedId = "";

        public string GetBannerUnitId()
        {
#if UNITY_IOS
            return useTestAds || string.IsNullOrEmpty(prodIosBannerId) ? testIosBannerId : prodIosBannerId;
#else
            return useTestAds || string.IsNullOrEmpty(prodAndroidBannerId) ? testAndroidBannerId : prodAndroidBannerId;
#endif
        }

        public string GetInterstitialUnitId()
        {
#if UNITY_IOS
            return useTestAds || string.IsNullOrEmpty(prodIosInterstitialId) ? testIosInterstitialId : prodIosInterstitialId;
#else
            return useTestAds || string.IsNullOrEmpty(prodAndroidInterstitialId) ? testAndroidInterstitialId : prodAndroidInterstitialId;
#endif
        }

        public string GetRewardedUnitId()
        {
#if UNITY_IOS
            return useTestAds || string.IsNullOrEmpty(prodIosRewardedId) ? testIosRewardedId : prodIosRewardedId;
#else
            return useTestAds || string.IsNullOrEmpty(prodAndroidRewardedId) ? testAndroidRewardedId : prodAndroidRewardedId;
#endif
        }
    }
}
