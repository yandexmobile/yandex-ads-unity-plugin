# Change Log

## Version 8.8.0

#### Added

* Added methods to mute and unmute ads and set volume; on iOS they affect native video only, excluding In-Stream, HTML/MRAID and mediated ads

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.8.0
* Supported Android androidx.lifecycle:lifecycle-process version 2.4.1
* Supported Android io.appmetrica.analytics:analytics version 8.0.0
* Supported iOS Yandex Mobile Ads SDK version 8.8.0

## Version 8.7.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.7.0
* Supported iOS Yandex Mobile Ads SDK version 8.7.1

#### Fixed

* Fixed Android build errors in Unity projects with custom assembly definitions.
* Banners on Android 10 and lower no longer leave a gap of the navigation bar size at the screen edge when the app hides the system bars (immersive fullscreen)

#### Added

* Added iOS Swift Package Manager support for Yandex Mobile Ads

## Version 8.6.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.6.0
* Supported iOS Yandex Mobile Ads SDK version 8.6.0

#### Fixed

* Horizontally centered banners on Android stay centered on the screen in landscape when the display cutout makes the safe insets asymmetric
* Banners on Android no longer leave an extra gap of a system bar height, such as the navigation bar under a bottom banner, when the app is not drawn behind the system bars

## Version 8.5.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.5.0
* Supported iOS Yandex Mobile Ads SDK version 8.5.0

## Version 8.4.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.4.0
* Supported iOS Yandex Mobile Ads SDK version 8.4.0

#### Fixed

* `Banner.GetInfo()` no longer throws `NoSuchMethodError` on Android

## Version 8.3.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.3.0
* Supported iOS Yandex Mobile Ads SDK version 8.3.0

## Version 8.2.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.2.0
* Supported iOS Yandex Mobile Ads SDK version 8.2.1

## Version 8.1.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.1.0
* Supported iOS Yandex Mobile Ads SDK version 8.1.0

## Version 8.0.1

#### Fixed
* Supported build with AGP 9 (#181)
* Add missing YandexAds class to unitypackage

## Version 8.0.0

#### Breaking Changes

* `AdRequest.Builder` removed. Use `AdRequest(adUnitId, ...)` constructor directly.
* Targeting fields (`Age`, `Gender`, `Location`, `ContextQuery`, `ContextTags`) removed from `AdRequest`. Use new `AdTargeting` class.
* `Banner(blockId, adSize, position)` constructor changed to `Banner(adSize, position)`. Pass `adUnitId` via `AdRequest` in `LoadAd`.
* `MobileAds` class renamed to `YandexAds`. All static methods (`SetUserConsent`, `SetLocationTracking`, `SetAgeRestricted`, `ShowDebugPanel`) are now called on `YandexAds`.
* `BannerAdSize` factory methods renamed: `FixedSize` → `Fixed`, `StickySize` → `Sticky`, `InlineSize` → `Inline`.
* `RewardedAdLoader.OnAdLoaded` and `OnAdFailedToLoad` events removed. Use `LoadAd(request, onLoaded, onFailed)` or `async LoadAd(request)`.
* `InterstitialAdLoader.OnAdLoaded` and `OnAdFailedToLoad` events removed. Use `LoadAd(request, onLoaded, onFailed)` or `async LoadAd(request)`.
* `AppOpenAdLoader.OnAdLoaded` and `OnAdFailedToLoad` events removed. Use `LoadAd(request, onLoaded, onFailed)` or `async LoadAd(request)`.

#### Added

* `AdTargeting` — new class for user targeting data (`Age`, `Gender`, `Location`, `ContextQuery`, `ContextTags`).
* `Creative` — new class with ad creative metadata (`CreativeId`, `CampaignId`, `PlaceId`).
* `AdInfo.ExtraData` — extra data string of the ad.
* `AdInfo.PartnerText` — partner text string (ADFOX).
* `AdInfo.Creatives` — list of `Creative` objects for the ad.
* `AppOpenAd.GetInfo()` — returns `AdInfo` for the loaded app open ad.
* `Banner.GetInfo()` — returns `AdInfo` for the loaded banner ad.
* `RewardedAdLoader.LoadAd(request, onLoaded, onFailed)` — closure-based ad loading.
* `RewardedAdLoader.LoadAd(request)` — async/await ad loading returning `Task<RewardedAd>`.
* `InterstitialAdLoader.LoadAd(request, onLoaded, onFailed)` — closure-based ad loading.
* `InterstitialAdLoader.LoadAd(request)` — async/await ad loading returning `Task<Interstitial>`.
* `AppOpenAdLoader.LoadAd(request, onLoaded, onFailed)` — closure-based ad loading.
* `AppOpenAdLoader.LoadAd(request)` — async/await ad loading returning `Task<AppOpenAd>`.

#### Updated

* Supported Android Yandex Mobile Ads SDK version 8.0.0
* Supported iOS Yandex Mobile Ads SDK version 8.0.0

## Version 7.18.2

#### Updated

* Supported iOS Yandex Mobile Ads SDK version 7.18.4
* UPM fix

## Version 7.18.1

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.18.2
* Supported iOS Yandex Mobile Ads SDK version 7.18.3

## Version 7.18.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.18.1
* Supported iOS Yandex Mobile Ads SDK version 7.18.1

## Version 7.17.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.17.0
* Supported iOS Yandex Mobile Ads SDK version 7.17.1

## Version 7.16.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.16.0
* Supported iOS Yandex Mobile Ads SDK version 7.16.0

## Version 7.15.1

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.15.1

## Version 7.15.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.15.0.1

## Version 7.14.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.15.0
* Supported iOS Yandex Mobile Ads SDK version 7.15.1

## Version 7.13.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.13.0
* Supported iOS Yandex Mobile Ads SDK version 7.13.0

## Version 7.12.1

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.12.1
* Supported iOS Yandex Mobile Ads SDK version 7.12.1

## Version 7.12.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.12.0
* Supported iOS Yandex Mobile Ads SDK version 7.12.0

## Version 7.11.1

#### Fixed

* Fixed AdaptersInfo window

## Version 7.11.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.11.0
* Supported iOS YandexMobileAds version 7.11.1

## Version 7.10.1

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.10.1
* Supported iOS YandexMobileAds version 7.10.1

## Version 7.10.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.10.0
* Supported iOS YandexMobileAds version 7.10.0

## Version 7.9.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.9.0
* Supported iOS YandexMobileAds version 7.9.0

## Version 7.8.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.8.0
* Supported iOS YandexMobileAds version 7.8.0

## Version 7.7.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.7.0
* Supported iOS YandexMobileAds version 7.7.0

## Version 7.6.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.6.0
* Supported iOS YandexMobileAds version 7.6.0

## Version 7.5.0

#### Added

* Debug Panel support for iOS.

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.5.0
* Supported iOS YandexMobileAds version 7.5.1
* Supported iOS DivKit version 30.16.0

## Version 7.4.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.4.0
* Supported iOS YandexMobileAds version 7.4.0
* Supported iOS DivKit version 30.12.0

## Version 7.3.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.3.0
* Supported iOS YandexMobileAds version 7.3.2
* Supported iOS DivKit version 30.11.0

## Version 7.2.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.2.0
* Supported iOS YandexMobileAds version 7.2.0
* Supported iOS DivKit version 30.7.0

## Version 7.1.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.1.0
* Supported iOS YandexMobileAds version 7.1.0
* Supported iOS DivKit version 30.2.0

## Version 7.0.1

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.0.1
* Supported iOS YandexMobileAds version 7.0.1

## Version 7.0.0

#### Added

* Debug Panel support for Android.

#### Updated

* Supported Android Yandex Mobile Ads SDK version 7.0.0
* Supported iOS YandexMobileAds version 7.0.0

## Version 6.4.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 6.4.0
* Supported iOS YandexMobileAds version 6.4.0

## Version 6.3.0

#### Updated

* Supported Android Yandex Mobile Ads SDK version 6.3.0
* Supported iOS YandexMobileAds version 6.3.0

## Version 6.1.0

#### Added

* Ability to get calculated banner size before loading

#### Updated

* Supported Android SDK version 6.1.0
* Supported iOS SDK Version 6.1.0

## Version 6.0.0

#### Updated
* Added App Open Ad format
* Supported Android SDK version 6.0.0
    * Improvements and optimizations
* Supported iOS SDK version 6.0.0
    * Improvements and optimizations
* Changed versioning to match the major version of the native SDK's

#### Breaking changes

* New banner ad size API
* Interstitial ad loading and ad show API decomposition
* Rewarded ad loading and ad show API decomposition

## Version 2.9.0

#### Updated

* Supported Android SDK version 5.10.0
    * Improvements and optimizations
* Supported iOS SDK version 5.9.0
    * Improvements and optimizations

## Version 2.8.0

#### Updated

* Supported Android SDK version 5.9.0
    * Improved logs for SDK correct integration check
    * Improvements and optimizations
* Supported iOS SDK version 5.8.0
    * Added improvements and fixes
    * Updated integration logs

## Version 2.7.0

#### Updated

* Supported Android SDK version 5.5.1
    * Improvements and optimizations
* Supported iOS SDK version 5.5.0
    * Improvements and optimizations

## Version 2.6.0

#### Updated

* Supported Android SDK version 5.5.0
    * Improvements and optimizations
    * Updated minimum supported Android SDK version to 16 API level
* Supported iOS SDK version 5.4.0
    * Removed support of deprecated Bitcode
    * Improvements and optimizations

## Version 2.5.0

#### Updated

* Supported iOS SDK version 5.3.1
    * Updated minimum supported version to iOS 12
    * Improvements and optimizations

## Version 2.4.0

#### Updated

* Supported Android SDK version 5.4.0
* Added COPPA support

## Version 2.3.0

#### Updated

* Supported iOS SDK version 5.2.1
* Supported Android SDK version 5.3.0

## Version 2.2.1

#### Updated

* Supported Android SDK version 5.2.1

## Version 2.2.0

#### Updated

* Deprecated fixed banner sizes
* Supported iOS SDK version 5.1.0
    * Improvements and optimizations
* Supported Android SDK version 5.2.0
    * Improvements and optimizations
    * Updated Android Gradle plugin version to 7.1.3

## Version 2.1.1

#### Updated

* Supported Android SDK version 5.1.1

## Version 2.1.0

#### Updated

* Supported iOS SDK version 5.0.2
    * Improvements and optimizations
* Supported Android SDK version 5.1.0
    * Fixed ANR issue
    * Improvements and optimizations

## Version 2.0.0

#### Updated

* Supported iOS SDK version 5.0.0
    * Added improvements for fullscreen designs
    * Updated minimum supported version to iOS 10
    * Migrated to XCFramework
    * Added click callback
* Supported Android SDK version 5.0.0
    * Added improvements for fullscreen designs
    * Added Kotlin dependency
    * Added automatic SDK initialization
    * Removed deprecated and legacy API
    * Added click callback
* Other improvements and optimizations

## Version 1.1.0

#### Updated

* Main Yandex Mobile Ads package distributed only for use with Google Resolver
* Supported iOS SDK version 4.4.1
    * Added support for delayed close button in interstitial ads
    * Added support for SKAdNetwork 3.0
    * Added improvements for fullscreen designs
* Supported Android SDK version 4.4.0
    * Optimized rendering of rewarded ads
    * Added improvements for fullscreen designs
* Other improvements and optimizations

## Version 1.0.0

#### Updated

* Supported iOS SDK version 4.1.2
    * Added ad impression callbacks
    * Added support for SKAdNetwork
    * Added improvements for interstitial design
    * Optimized loading of rewarded ads
* Supported Android SDK version 4.1.0
    * Improved ads tracking
    * Improved impression tracking
    * Improved requests retry policy
* Other improvements and optimizations

## Version 0.6.0

#### Updated

* Supported Android SDK version 3.0.0
* Supported iOS SDK version 2.20.0
* Improvements and optimizations

## Version 0.5.0

#### Updated

* Supported Android SDK version 2.160
* Supported iOS SDK version 2.16.0
* Support sticky and flexible banner sizes

## Version 0.4.0

#### Updated

* Supported Android SDK version 2.112
* Supported iOS SDK version 2.14.0
* Improvements and optimizations

## Version 0.3.2

#### Updated

* Supported Android SDK version 2.110
* Supported iOS SDK version 2.13.3
* Improvements and optimizations

## Version 0.3.1

#### Added

* MoPub mediation

#### Updated

* Improvements and optimizations

#### Fixed

* Fixed IL2CPP build

## Version 0.3.0

#### Added

* Ability to specify age and gender in ad request
* Support for GDPR to obtain and manage consent from users from GDPR region to serve personalized ads
* UnityAds mediation

#### Fixed

* Fixed displaying banner in safe area on iOS

## Version 0.2.0

#### Added

* Support for Rewarded Ads

#### Updated

* Improvements and optimizations

## Version 0.1.1

#### Updated

* Improvements and optimizations

#### Fixed

* Fixed ads loading for iOS

## Version 0.1.0

#### Added

* Support for Banner Ads
* Support for Interstitial Ads
