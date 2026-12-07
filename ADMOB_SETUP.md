# Google AdMob Setup Guide (Unity)

**Car Route Puzzle** includes a reusable, production-structured `AdManager` (`Assets/_Game/Scripts/Ads/AdManager.cs`) and `AdConfig` ScriptableObject (`Assets/_Game/ScriptableObjects/Configurations/AdConfig.asset`).

Out of the box, the project compiles cleanly without requiring the external SDK and uses safe Google test-mode simulation so the game runs and all reserved UI areas (such as the bottom banner strip) can be tested immediately.

## 1. Install the Official Google Mobile Ads Unity Plugin
1. Download the latest **Google Mobile Ads Unity Plugin** (`.unitypackage`) from the official repository:
   `https://github.com/googleads/googleads-mobile-unity/releases`
2. In Unity: **Assets → Import Package → Custom Package...** and import `GoogleMobileAds-v*.unitypackage`.
3. When prompted by the **External Dependency Manager for Unity (EDM4U)**, allow Android Gradle/CocoaPods dependency resolution.

## 2. Configure AdMob App IDs
1. In Unity, open **Assets → Google Mobile Ads → Settings...**
2. Enable **Google AdMob** and enter your App IDs:
   - **Test Android App ID**: `ca-app-pub-3940256099942544~3347511713`
   - **Test iOS App ID**: `ca-app-pub-3940256099942544~1458002511`
   - For production builds, replace these with your real AdMob App IDs from the AdMob Console.

## 3. Enable Live AdMob SDK Compilation
1. Open **Edit → Project Settings → Player → Other Settings → Scripting Define Symbols** (for Android and iOS build targets).
2. Add `GOOGLE_MOBILE_ADS` and click **Apply**.
3. `AdManager.cs` will automatically compile against `GoogleMobileAds.Api` (`MobileAds`, `BannerView`, `InterstitialAd`, `RewardedAd`).

## 4. Configure Ad Unit IDs (`AdConfig.asset`)
1. Select `Assets/_Game/Resources/AdConfig.asset` (or `Assets/_Game/ScriptableObjects/Configurations/AdConfig.asset`).
2. Keep **Use Test Ads** checked (`true`) during development and QA. It uses Google's official test ad unit IDs:
   - **Android Banner**: `ca-app-pub-3940256099942544/6300978111`
   - **Android Interstitial**: `ca-app-pub-3940256099942544/1033173712`
   - **Android Rewarded**: `ca-app-pub-3940256099942544/5224354917`
   - **iOS Banner**: `ca-app-pub-3940256099942544/2934735716`
   - **iOS Interstitial**: `ca-app-pub-3940256099942544/4411468910`
   - **iOS Rewarded**: `ca-app-pub-3940256099942544/1712485313`
3. Before releasing to Google Play / App Store:
   - Enter your production Ad Unit IDs in the `Prod ...` fields of `AdConfig`.
   - Uncheck **Use Test Ads**.

## 5. Ad Placement Behavior
- **Banner Ad**: Shown at `AdPosition.Bottom` in `GameScene`. A dedicated bottom banner strip (`BannerAdPlaceholderUI`) reserves space below the gameplay buttons so ads never overlap the board or controls.
- **Interstitial Ad**: Triggered only at natural breaks when pressing **Next Level** after completing a level (every `levelsBetweenInterstitials` levels, default `3`).
- **Rewarded Ad**: Used optionally for extra moves when out of moves or hints after Level 5; rewards are granted strictly inside the SDK's reward-earned callback.
