using System;
using Unity.Services.LevelPlay;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class UnityAdsAdvertisementProvider : IAdvertisementProvider, IDisposable
    {
        public event Action RewardEarned;

        private bool _isInitialized;
        private LevelPlayRewardedAd _rewardedAd;
        private LevelPlayInterstitialAd _interstitialAd;

        [Inject]
        private void Construct(ActualAdsPlatformIdProvider appIdProvider)
        {
            LevelPlay.OnInitFailed += OnInitFailed;
            LevelPlay.OnInitSuccess += OnInitSuccess;

            LevelPlay.Init(appIdProvider.GetAppId());
        }

        private void OnInitSuccess(LevelPlayConfiguration configuration)
        {
            _rewardedAd = new(LevelPlayAdUnitIds.REWARDED);
            _interstitialAd = new(LevelPlayAdUnitIds.INTERSTITIAL);

            _rewardedAd.OnAdLoadFailed += OnRewardedLoadFailed;
            _interstitialAd.OnAdLoadFailed += OnInterstitialLoadFailed;
            _rewardedAd.OnAdRewarded += OnAdRewarded;

            _isInitialized = true;
            LoadAdvertisement();
        }

        private void OnAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
        {
            RewardEarned?.Invoke();
        }

        private void OnInitFailed(LevelPlayInitError error)
        {
            Debug.LogError($"LEVEL PLAY ERR: Code: {error.ErrorCode}: Message: {error.ErrorMessage}");
        }


        public void LoadAdvertisement()
        {
            if (!_isInitialized)
            {
                return;
            }

            if (!_rewardedAd.IsAdReady())
            {
                _rewardedAd.LoadAd();
            }

            if (!_interstitialAd.IsAdReady())
            {
                _interstitialAd.LoadAd();
            }
        }


        private void OnRewardedLoadFailed(LevelPlayAdError error)
        {
            Debug.LogWarning($"LevelPlay Rewarded load failed: {error.ErrorCode}: {error.ErrorMessage}");
        }

        private void OnInterstitialLoadFailed(LevelPlayAdError error)
        {
            Debug.LogWarning($"LevelPlay Interstitial load failed: {error.ErrorCode}: {error.ErrorMessage}");
        }

        public void TryShowRewardedAdvertisement()
        {
            if (!_isInitialized || !_rewardedAd.IsAdReady())
            {
                return;
            }

            _rewardedAd.ShowAd();
            LoadAdvertisement();
        }

        public void TryShowInterstitialAdvertisement()
        {
            if (!_isInitialized || !_interstitialAd.IsAdReady())
            {
                return;
            }

            _interstitialAd.ShowAd();
            LoadAdvertisement();
        }

        public void Dispose()
        {
            if (_isInitialized)
            {
                _rewardedAd.OnAdLoadFailed -= OnRewardedLoadFailed;
                _interstitialAd.OnAdLoadFailed -= OnInterstitialLoadFailed;
                _rewardedAd.OnAdRewarded -= OnAdRewarded;
            }

            LevelPlay.OnInitFailed -= OnInitFailed;
            LevelPlay.OnInitSuccess -= OnInitSuccess;
        }
    }
}