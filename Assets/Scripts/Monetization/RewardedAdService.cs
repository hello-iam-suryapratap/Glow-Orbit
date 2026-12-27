using System;
using UnityEngine;
using GoogleMobileAds.Api;

namespace GlowOrbit.Monetization
{
    /// <summary>
    /// Service managing the lifecycle, loading, display, and reward callbacks of Rewarded Ads.
    /// Ensures single-use ad instances, duplicate reward prevention, and automatic preloading.
    /// </summary>
    public class RewardedAdService
    {
        private RewardedAd _rewardedAd;
        private bool _isLoading = false;
        private bool _isShowing = false;

        public bool IsLoading => _isLoading;
        public bool IsShowing => _isShowing;

        /// <summary>
        /// True if a rewarded ad is loaded and ready to be shown.
        /// </summary>
        public bool IsReady => _rewardedAd != null && _rewardedAd.CanShowAd();

        // Callbacks for AdManager state synchronization
        public event Action OnAdOpened;
        public event Action OnAdClosed;
        public event Action<string> OnAdFailedToShow;
        public event Action<string> OnAdFailedToLoad;
        public event Action OnAdLoaded;

        /// <summary>
        /// Loads a new Rewarded Ad. If an existing ad is already loaded or loading, this call is safely ignored unless forced.
        /// </summary>
        public void Load(bool force = false)
        {
            if (_isLoading)
            {
                Debug.Log("[RewardedAdService] Ad load already in progress.");
                return;
            }

            if (!force && IsReady)
            {
                Debug.Log("[RewardedAdService] Ad already loaded and ready.");
                return;
            }

            // Clean up previous instance before loading new one
            DestroyAd();

            _isLoading = true;
            string adUnitId = AdConfiguration.GetRewardedAdUnitId();
            Debug.Log($"[RewardedAdService] Loading Rewarded Ad: {adUnitId}");

            var adRequest = new AdRequest();
            RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    _isLoading = false;

                    if (error != null)
                    {
                        string errMsg = error.GetMessage() ?? "Unknown load error";
                        Debug.LogWarning($"[RewardedAdService] Failed to load Rewarded Ad: {errMsg}");
                        _rewardedAd = null;
                        OnAdFailedToLoad?.Invoke(errMsg);
                        return;
                    }

                    if (ad == null)
                    {
                        Debug.LogWarning("[RewardedAdService] Rewarded Ad loaded with null instance.");
                        _rewardedAd = null;
                        OnAdFailedToLoad?.Invoke("Null ad instance returned");
                        return;
                    }

                    Debug.Log("[RewardedAdService] Rewarded Ad successfully loaded.");
                    _rewardedAd = ad;
                    RegisterEventHandlers(_rewardedAd);
                    OnAdLoaded?.Invoke();
                });
            });
        }

        /// <summary>
        /// Shows the currently loaded Rewarded Ad.
        /// Safe against concurrent invocations, double-rewards, and unearned rewards.
        /// </summary>
        public void Show(Action onRewardGranted, Action onClosed = null, Action<string> onFailed = null)
        {
            if (_isShowing)
            {
                Debug.LogWarning("[RewardedAdService] Attempted to show ad while another ad is already displaying.");
                onFailed?.Invoke("Ad is already showing.");
                return;
            }

            if (!IsReady)
            {
                Debug.LogWarning("[RewardedAdService] Attempted to show unready Rewarded Ad.");
                onFailed?.Invoke("Rewarded Ad is not ready.");
                return;
            }

            _isShowing = true;
            bool rewardEarned = false;
            bool hasClosedOrFailed = false;

            // Local copy of ad reference to prevent race conditions during cleanup
            RewardedAd adToShow = _rewardedAd;
            _rewardedAd = null; // Mark as consumed immediately so it cannot be shown twice

            // Unregister general event handlers to attach single-use invocation handlers
            UnregisterEventHandlers(adToShow);

            adToShow.OnAdFullScreenContentOpened += () =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.Log("[RewardedAdService] Rewarded Ad opened full screen.");
                    OnAdOpened?.Invoke();
                });
            };

            adToShow.OnAdFullScreenContentClosed += () =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.Log("[RewardedAdService] Rewarded Ad closed.");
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
                            Debug.LogWarning($"[RewardedAdService] Error destroying ad: {e.Message}");
                        }

                        OnAdClosed?.Invoke();
                        onClosed?.Invoke();

                        // Preload next ad for the next opportunity
                        Load();
                    }
                });
            };

            adToShow.OnAdFullScreenContentFailed += (AdError error) =>
            {
                string errMsg = error != null ? error.GetMessage() : "Ad display error";
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    Debug.LogWarning($"[RewardedAdService] Rewarded Ad failed to show: {errMsg}");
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
                            Debug.LogWarning($"[RewardedAdService] Error destroying ad: {e.Message}");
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
                // Present the ad with authoritative reward callback
                adToShow.Show((Reward reward) =>
                {
                    UnityMainThreadDispatcher.Enqueue(() =>
                    {
                        // Strict guard: Reward must ONLY be granted from this official callback, exactly once
                        if (!rewardEarned)
                        {
                            rewardEarned = true;
                            Debug.Log($"[RewardedAdService] User earned reward: {reward?.Type} ({reward?.Amount})");
                            onRewardGranted?.Invoke();
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"[RewardedAdService] Exception executing Show(): {ex.Message}");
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
                        catch (Exception e)
                        {
                            Debug.LogWarning($"[RewardedAdService] Error destroying ad after show exception: {e.Message}");
                        }

                        OnAdFailedToShow?.Invoke(ex.Message);
                        onFailed?.Invoke(ex.Message);

                        Load();
                    }
                });
            }
        }

        private void RegisterEventHandlers(RewardedAd ad)
        {
            if (ad == null) return;
            // General handlers for lifecycle before Show is called
            ad.OnAdPaid += (AdValue adValue) =>
            {
                Debug.Log($"[RewardedAdService] Ad paid: {adValue.Value} {adValue.CurrencyCode}");
            };
        }

        private void UnregisterEventHandlers(RewardedAd ad)
        {
            // Event handlers in modern Google Mobile Ads Unity are reset upon object destruction.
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
            if (_rewardedAd != null)
            {
                try
                {
                    _rewardedAd.Destroy();
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[RewardedAdService] Error destroying rewarded ad: {e.Message}");
                }
                _rewardedAd = null;
            }
        }
    }
}
