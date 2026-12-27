using UnityEngine;

namespace GlowOrbit.Monetization
{
    /// <summary>
    /// Centralized configuration for Google Mobile Ads (AdMob) IDs and settings.
    /// All ad unit IDs are defined here to prevent hardcoding across multiple scripts.
    /// </summary>
    public enum AdEnvironment
    {
        Development,
        Production
    }

    /// <summary>
    /// Centralized configuration for Google Mobile Ads (AdMob) IDs and settings.
    /// All ad unit IDs are defined here to prevent hardcoding across multiple scripts.
    /// Structurally separates Development/Test environments from Production release configurations.
    /// </summary>
    public static class AdConfiguration
    {
        // =========================================================================
        // GOOGLE OFFICIAL ANDROID TEST IDS (DEVELOPMENT ONLY)
        // DEVELOPMENT TEST ID — MUST NEVER BE USED IN A PRODUCTION RELEASE
        // =========================================================================
        public const string AndroidTestAppId = "ca-app-pub-3940256099942544~3347511713";
        public const string AndroidTestRewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
        public const string AndroidTestInterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";

        // =========================================================================
        // PRODUCTION ADMOB IDS (PLACEHOLDERS — TO BE CONFIGURED BEFORE LAUNCH)
        // DO NOT INVENT OR HARDCODE FAKE PRODUCTION IDS
        // Configure these in the production build profile or CI/CD secrets before store release
        // =========================================================================
        public const string AndroidProductionAppId = "";
        public const string AndroidProductionRewardedAdUnitId = "";
        public const string AndroidProductionInterstitialAdUnitId = "";

        /// <summary>
        /// Active monetization environment.
        /// Defaults to Development during development and internal testing.
        /// </summary>
        public static AdEnvironment Environment { get; set; } = AdEnvironment.Development;

        /// <summary>
        /// Backwards-compatible alias for Environment == AdEnvironment.Development.
        /// </summary>
        public static bool IsTestMode
        {
            get => Environment == AdEnvironment.Development;
            set => Environment = value ? AdEnvironment.Development : AdEnvironment.Production;
        }

        /// <summary>
        /// True if the current active ad configuration is resolving to Google Test IDs.
        /// </summary>
        public static bool IsUsingTestAds
        {
            get
            {
                if (Environment == AdEnvironment.Development) return true;
                return string.IsNullOrEmpty(AndroidProductionRewardedAdUnitId) ||
                       string.IsNullOrEmpty(AndroidProductionInterstitialAdUnitId) ||
                       GetRewardedAdUnitId() == AndroidTestRewardedAdUnitId ||
                       GetInterstitialAdUnitId() == AndroidTestInterstitialAdUnitId;
            }
        }

        /// <summary>
        /// Validates whether the active ad configuration is safe for the intended build type.
        /// If isReleaseBuild is true, test IDs are strictly rejected.
        /// </summary>
        public static bool ValidateConfiguration(bool isReleaseBuild, out string message)
        {
            if (isReleaseBuild)
            {
                if (Environment == AdEnvironment.Development || IsUsingTestAds)
                {
                    message = "TEST ADS CONFIGURED — DO NOT SHIP: Release build requires Production environment and valid non-test AdMob unit IDs.";
                    Debug.LogError($"[AdConfiguration] {message}");
                    return false;
                }

                if (string.IsNullOrEmpty(AndroidProductionAppId) ||
                    string.IsNullOrEmpty(AndroidProductionRewardedAdUnitId) ||
                    string.IsNullOrEmpty(AndroidProductionInterstitialAdUnitId))
                {
                    message = "TEST ADS CONFIGURED — DO NOT SHIP: One or more production AdMob IDs are missing.";
                    Debug.LogError($"[AdConfiguration] {message}");
                    return false;
                }

                message = "Ad configuration is valid for release.";
                return true;
            }
            else
            {
                message = "TEST ADS CONFIGURED — DO NOT SHIP (Safe Development / Testing Mode Active)";
                Debug.Log($"[AdConfiguration] {message}");
                return true;
            }
        }

        // =========================================================================
        // INTERSTITIAL MONETIZATION RULES & THRESHOLDS (GDD SPECIFICATION)
        // =========================================================================
        /// <summary>
        /// Number of eligible game-over losses required to trigger an interstitial ad.
        /// Configurable: default is 5.
        /// </summary>
        public static int InterstitialLossThreshold { get; set; } = 5;

        /// <summary>
        /// Time-based cooldown in seconds between interstitial ads to prevent frequent appearances.
        /// Configurable: default is 120 seconds.
        /// </summary>
        public static float InterstitialCooldownSeconds { get; set; } = 120f;

        /// <summary>
        /// Master toggle enabling or disabling interstitial ads.
        /// Defaults to true.
        /// </summary>
        public static bool IsInterstitialEnabled { get; set; } = true;

        /// <summary>
        /// Gets the active Rewarded Ad Unit ID for the current platform and configuration.
        /// </summary>
        public static string GetRewardedAdUnitId()
        {
#if UNITY_ANDROID
            if (Environment == AdEnvironment.Development || string.IsNullOrEmpty(AndroidProductionRewardedAdUnitId))
            {
                return AndroidTestRewardedAdUnitId;
            }
            return AndroidProductionRewardedAdUnitId;
#else
            // Fallback for Editor or other platforms
            return AndroidTestRewardedAdUnitId;
#endif
        }

        /// <summary>
        /// Gets the active Interstitial Ad Unit ID for the current platform and configuration.
        /// </summary>
        public static string GetInterstitialAdUnitId()
        {
#if UNITY_ANDROID
            if (Environment == AdEnvironment.Development || string.IsNullOrEmpty(AndroidProductionInterstitialAdUnitId))
            {
                return AndroidTestInterstitialAdUnitId;
            }
            return AndroidProductionInterstitialAdUnitId;
#else
            // Fallback for Editor or other platforms
            return AndroidTestInterstitialAdUnitId;
#endif
        }

        /// <summary>
        /// Gets the active App ID for the current platform and configuration.
        /// </summary>
        public static string GetAppId()
        {
#if UNITY_ANDROID
            if (Environment == AdEnvironment.Development || string.IsNullOrEmpty(AndroidProductionAppId))
            {
                return AndroidTestAppId;
            }
            return AndroidProductionAppId;
#else
            return AndroidTestAppId;
#endif
        }
    }
}
