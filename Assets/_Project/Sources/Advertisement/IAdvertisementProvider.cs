using System;

namespace Asteroids
{
    public interface IAdvertisementProvider
    {
        public event Action RewardEarned;
        public void LoadAdvertisement();
        public void TryShowRewardedAdvertisement();
        public void TryShowInterstitialAdvertisement();
    }
}