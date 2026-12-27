using System;
using UnityEngine;
using GoogleMobileAds.Api;

namespace GlowOrbit.Monetization
{
    /// <summary>
    /// Service managing the lifecycle, loading, display, and cleanup of Interstitial Ads.
    /// Ensures single-use ad instances and automatic preloading.
    /// </summary>
    public class InterstitialAdService
    {
        private InterstitialAd _interstitialAd;
        private bool _isLoading = false;
        private bool _isShowing = false;

        public bool IsLoading => _isLoading;
        public bool IsShowing => _isShowing;

        /// <summary>
        /// True if an interstitial ad is loaded and ready to be shown.
        /// </summary>
        public bool IsReady => _interstitialAd != null && _interstitialAd.CanShowAd();

        // Callbacks for AdManager state synchronization
        public event Action OnAdOpened;
        public event Action OnAdClosed;
        public event Action<string> OnAdFailedToShow;
        public event Action<string> OnAdFailedToLoad;
        public event Action OnAdLoaded;

        /// <summary>
        /// Loads a new Interstitial Ad. If an existing ad is already loaded or loading, this call is safely ignored unless forced.
        /// </summary>
        public void Load(bool force = false)
        {
            if (_isLoading)
            {
                Debug.Log("[InterstitialAdService] Interstitial load already in progress.");
                return;
            }

            if (!force && IsReady)
            {
                Debug.Log("[InterstitialAdService] Interstitial already loaded and ready.");
                return;
            }

            // Clean up previous instance before loading new one
            DestroyAd();

            _isLoading = true;
            string adUnitId = AdConfiguration.GetInterstitialAdUnitId();
            Debug.Log($"[InterstitialAdService] Loading Interstitial Ad: {adUnitId}");

            var adRequest = new AdRequest();
            InterstitialAd.Load(adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    _isLoading = false;

                    if (error != null)
                    {
                        string errMsg = error.GetMessage() ?? "Unknown load error";
                        Debug.LogWarning($"[InterstitialAdService] Failed to load Interstitial Ad: {errMsg}");
                        _interstitialAd = null;
                        OnAdFailedToLoad?.Invoke(errMsg);
                        return;
                    }

                    if (ad == null)
                    {
                        Debug.LogWarning("[InterstitialAdService] Interstitial Ad loaded with null instance.");
                        _interstitialAd = null;
                        OnAdFailedToLoad?.Invoke("Null ad instance returned");
                        return;
                    }

                    Debug.Log("[InterstitialAdService] Interstitial Ad successfully loaded.");
                    _interstitialAd = ad;
                    RegisterEventHandlers(_interstitialAd);
                    OnAdLoaded?.Invoke();
                });
            });
        }

        /// <summary>
        /// Shows the currently loaded Interstitial Ad.
        /// If unavailable, silently fails and continues the game.
        /// </summary>
        public void Show(Action onClosed = null, Action<string> onFailed = null)
        {
            if (_isShowing)
            {
                Debug.LogWarning("[InterstitialAdService] Attempted to show interstitial while another ad is already displaying.");
                onFailed?.Invoke("Ad is already showing.");
                return;
            }

            if (!IsReady)
            {
                Debug.Log("[InterstitialAdService] Interstitial not ready. Continuing gameplay without ad.");
                onFailed?.Invoke("Interstitial Ad is not ready.");
                return;
            }

            _isShowing = true;
            bool hasClosedOrFailed = false;

            // Local copy of ad reference to prevent race conditions during cleanup
            InterstitialAd adToShow = _interstitialAd;
            _interstitialAd = null; // Mark as consumed immediately so it cannot be shown twice

            adToShow.OnAdFullScreenContentOpened += () =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.Log("[InterstitialAdService] Interstitial opened full screen.");
                    OnAdOpened?.Invoke();
                });
            };

            adToShow.OnAdFullScreenContentClosed += () =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.Log("[InterstitialAdService] Interstitial closed.");
                    if (!hasClosedOrFailed)
                    {
                        hasClosedOrFailed = true;
                        _isShowing = false;

                        // Clean up consumed ad
                        try
                        {
                            adToShow.Destroy();
                        }
                        catch (Exception e)
                        {
                            Debug.LogWarning($"[InterstitialAdService] Error destroying ad on close: {e.Message}");
                        }

                        OnAdClosed?.Invoke();
                        onClosed?.Invoke();

                        // Preload next ad
                        Load();
                    }
                });
            };

            adToShow.OnAdFullScreenContentFailed += (AdError error) =>
            {
                string errMsg = error != null ? error.GetMessage() : "Interstitial display error";
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.LogWarning($"[InterstitialAdService] Interstitial failed to show: {errMsg}");
                    if (!hasClosedOrFailed)
                    {
                        hasClosedOrFailed = true;
                        _isShowing = false;

                        try
                        {
                            adToShow.Destroy();
                        }
                        catch (Exception e)
                        {
                            Debug.LogWarning($"[InterstitialAdService] Error destroying ad on failure: {e.Message}");
                        }

                        OnAdFailedToShow?.Invoke(errMsg);
                        onFailed?.Invoke(errMsg);

                        // Preload next ad
                        Load();
                    }
                });
            };

            try
            {
                adToShow.Show();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[InterstitialAdService] Exception executing Show(): {ex.Message}");
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    if (!hasClosedOrFailed)
                    {
                        hasClosedOrFailed = true;
                        _isShowing = false;
                        try
                        {
                            adToShow.Destroy();
                        }
                        catch { }
                        OnAdFailedToShow?.Invoke(ex.Message);
                        onFailed?.Invoke(ex.Message);
                        Load();
                    }
                });
            }
        }

        private void RegisterEventHandlers(InterstitialAd ad)
        {
            if (ad == null) return;
            ad.OnAdPaid += (AdValue adValue) =>
            {
                Debug.Log($"[InterstitialAdService] Ad paid: {adValue.Value} {adValue.CurrencyCode}");
            };
        }

        /// <summary>
        /// Resets the internal showing state.
        /// </summary>
        public void ResetShowingState()
        {
            _isShowing = false;
        }

        /// <summary>
        /// Destroys and cleans up the active ad instance.
        /// </summary>
        public void DestroyAd()
        {
            _isShowing = false;
            if (_interstitialAd != null)
            {
                try
                {
                    _interstitialAd.Destroy();
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[InterstitialAdService] Error destroying interstitial ad: {e.Message}");
                }
                _interstitialAd = null;
            }
        }
    }
}
