# Yandex Mobile Ads plugin for Unity

This repository contains Yandex Mobile Ads plugin for Unity. This plugin allows Unity developers to easily integrate Yandex
Mobile Ads in Android and iOS apps.

## Documentation

Documentation could be found at the [official website][DOCUMENTATION]

## License

EULA is available at [EULA website][LICENSE]

## Dependencies and iOS migration

Install **one** External Dependency Manager (EDM) for Android and iOS. The core
UPM package no longer installs EDM automatically. Without Google Mobile Ads, use
[Google resolver] 1.2.190. With Google Mobile Ads 11.7.0 from UPM, use its Unity
EDM 2.1.1 instead. If switching to Google UPM, remove the standalone MAX UPM
adapter first, then remove the legacy resolver.

iOS export requires Unity 2021.3 or later with iOS Build Support and Swift Package
Manager Integration enabled in the EDM iOS Resolver settings. The AdMob adapter
from UPM requires Unity 2022.3 or later. The SDK and mediation adapters now use
Swift packages exclusively. The separately released Ad Quality plugin still
requires CocoaPods and is incompatible with this iOS integration.

When using AdMob or MAX without the core Yandex Unity plugin, set CocoaPods
Integration to None, disable automatic CocoaPods installation and empty Podfile
generation, and restart Unity. Leave Podfile Generation enabled so the resolver
reads Swift package declarations at startup.

1. Update the SDK and adapters together. When upgrading from `.unitypackage`,
   back up your scenes and prefabs in version control and record Yandex component
   settings, including ad unit IDs. Remove the old Yandex `iOS*PostProcess.cs` scripts
   from `Assets/YandexMobileAds/Editor`. After import, check scenes and prefabs in
   the Inspector. If a GUID change causes `Missing Script`, reassign the matching
   Yandex script and restore settings and references from the backup before saving.
2. Use either full mediation or individual network adapters. Update any third-party
   plugin that only supplies pods to a version with Swift package support.
3. Export to an empty directory and open `Unity-iPhone.xcodeproj`. Use a clean
   build folder after changing dependencies.

## Quick start

### Using OpenUPM CLI

To download Yandex Mobile Ads plugin for Unity to your project you can use the following command:
```
openupm add com.yandex.mobileads
```

### Using UPM

1. Open UPM settings by selecting Edit > Project Settings > Package Manager in the Unity menu

2. Add new scoped registry OpenUPM with URL `https://package.openupm.com` and scopes 'com.yandex', `com.google`

3. Open UPM by selecting Window -> Package Manager in the Unity menu

4. Go to My Registries and find `Yandex Mobile Ads plugin for Unity`

5. Click on Install. The package will be added to your project

### Using .unitypackage

1. To use Yandex Mobile Ads plugin for Unity in your project download the assets linked to the release ([Releases page](https://github.com/yandexmobile/yandex-ads-unity-plugin/releases))

2. Open your project in the Unity editor

3. Select `Assets > Import Package > Custom Package` and find the `yandex-mobileads-lite-<version>.unitypackage` file.

4. Make sure all of the files are selected and click Import.

5. Use the [EDM installation instructions](#dependencies-and-ios-migration) and resolve dependencies.

6. You can use one of demo scripts in folder `samples` to test plugin. Just add one of this files to your project.

## Ad audio settings

Use `YandexAds.AdVolumeController` on the Unity main thread to read and update
the SDK-wide ad audio settings on Android and iOS.

```csharp
using YandexMobileAds;

// Inside an async method on the Unity main thread:
var audio = YandexAds.AdVolumeController;
bool muted = await audio.GetIsMutedAsync();
float volume = await audio.GetVolumeAsync();
```

Each call reads the current SDK setting. Before any changes, mute is `false`
and volume is `1`. The getters describe global settings independently of any
individual ad player. `SetMutedAsync(bool)` preserves the saved volume, and
`SetVolumeAsync(float)` sets the volume in the range from 0 to 1 independently
of mute. The audio settings demo reads both values when the panel opens and
saves changes from its Toggle and Slider.

## Yandex Mobile Ads Mediation

Third-party networks can be connected to Yandex Mobile Ads Mediation in several steps:

1. Import `yandex-mobileads-lite-<version>.unitypackage` to your project

2. Import unity package of the desired third-party network

3. Use the [EDM installation instructions](#dependencies-and-ios-migration) and resolve dependencies.

4. Set up mediation according
   to [AdFox documentation](https://yandex.com/dev/mobile-ads/doc/plugins/unity/mob-mediation/list-network-docpage/)

## Third-party mediation

### AdMob

1. Integrate [Google Mobile Ads for Unity](https://developers.google.com/admob/unity/start) 11.7.0.

2. Import package `admob-mobileads-mediation-<version>.unitypackage` from the release assets

3. Use the [EDM installation instructions](#dependencies-and-ios-migration) and resolve dependencies.

4. Get the Block ID in the Yandex Partner interface for each Ad Unit created in AdMob. Then set up mediation
   in [the AdMob web interface](https://apps.admob.com).

   For more information, please visit our:
    * [Android AdMob setup documentation](https://yandex.ru/support2/mobile-ads/en/dev/android/admob-third)
    * [iOS AdMob setup documentation](https://yandex.ru/support2/mobile-ads/en/dev/ios/admob-third)

### AppLovin MAX

1. Integrate the [AppLovin MAX Unity plugin](https://support.axon.ai/en/max/unity/overview/integration/) 8.7.0 with EDM4U 1.2.190.

2. Import package `applovin-mobileads-mediation-<version>.unitypackage` from the release assets instead of the MAX Yandex adapter.

3. Use the [EDM installation instructions](#dependencies-and-ios-migration) and resolve dependencies.

4. Set up a [custom SDK network](https://support.axon.ai/en/max/mediated-network-guides/integrating-custom-sdk-networks/) in MAX:
   use `com.applovin.mediation.adapters.YandexCustomMediationAdapter` on Android and `YMAAppLovinMediationAdapter` on iOS,
   with the Yandex ad unit ID as the placement. This integration supports waterfall mediation.

### IronSource

1. Integrate [IronSource](https://developers.is.com/ironsource-mobile/unity/unity-plugin/)

2. Import package `ironsource-mobileads-mediation-<version>.unitypackage` from folder `third-party-networks-mediation`

3. Use the [EDM installation instructions](#dependencies-and-ios-migration) and resolve dependencies.

4. Get the Block ID in the Yandex Partner interface for each ad placement configured in Ironsource. Then set up
   mediation in [the Ironsource web interface](https://platform.ironsrc.com/partners/dashboard).

   For more information, please visit our:
    * [Android Ironsource setup documentation](https://yandex.com/support2/mobile-ads/en/dev/android/third-party-mediation)
    * [iOS Ironsource setup documentation](https://yandex.com/support2/mobile-ads/en/dev/ios/third-party-mediation)

## Unity packages

| Package                              | Description                                                                  |
|--------------------------------------|------------------------------------------------------------------------------|
| yandex-mobileads-lite-8.8.0         | Main Yandex Mobile Ads package distributed for use with [Google resolver]    |
| yandex-mobileads-mediation-8.8.0    | Main Mobile Ads Mediation package distributed for use with [Google resolver] |
| mobileads-google-mediation-8.8.0    | Admob mediation                                                              |
| mobileads-applovin-mediation-8.8.0  | AppLovin mediation                                                           |
| mobileads-chartboost-mediation-8.8.0| Chartboost mediation                                                         |
| mobileads-bigoads-mediation-8.8.0   | BigoAds mediation                                                            |
| mobileads-inmobi-mediation-8.8.0    | Inmobi mediation                                                             |
| mobileads-ironsource-mediation-8.8.0| IronSource mediation                                                         |
| mobileads-mintegral-mediation-8.8.0 | Mintegral mediation                                                          |
| mobileads-mytarget-mediation-8.8.0  | MyTarget mediation                                                           |
| mobileads-pangle-mediation-8.8.0    | Pangle mediation (Supported only by android)                                 |
| mobileads-startapp-mediation-8.8.0  | StartApp mediation                                                           |
| mobileads-tapjoy-mediation-8.8.0    | Tapjoy mediation (Supported only by android)                                 |
| mobileads-unityads-mediation-8.8.0  | UnityAds mediation                                                           |
| mobileads-vungle-mediation-8.8.0    | Vungle mediation                                                             |
| admob-mobileads-mediation-8.8.0     | Third-party mediation with AdMob                                       |
| applovin-mobileads-mediation-8.8.0  | Third-party mediation with AppLovin MAX                                |

[Google resolver]: https://github.com/googlesamples/unity-jar-resolver

[DOCUMENTATION]: https://yandex.ru/support2/mobile-ads/ru/dev/unity

[LICENSE]: https://legal.yandex.com/partner_ch/
