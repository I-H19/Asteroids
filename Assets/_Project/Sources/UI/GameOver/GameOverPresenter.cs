using System;
using UnityEngine;
using VContainer;

namespace Asteroids
{
    public class GameOverPresenter : IDisposable
    {
        private GameModel _gameModel;
        private RestartPanelView _restartPanelView;
        private ContinueAdOfferView _continueAdOfferPanelView;
        private GameRestarter _gameRestarter;
        private GameResumer _gameResumer;
        private IAdvertisementProvider _advertisementProvider;


        [Inject]
        public void Construct(
            GameModel gameModel,
            GameView gameView,
            GameRestarter gameRestarter,
            GameResumer gameResumer,
            IAdvertisementProvider advertisementProvider)
        {
            _gameModel = gameModel;
            _restartPanelView = gameView.RestartPanelView;
            _continueAdOfferPanelView = gameView.ContinueAdOfferView;
            _gameRestarter = gameRestarter;
            _gameResumer = gameResumer;
            _advertisementProvider = advertisementProvider;
        }

        public void Init()
        {
            Subscribe();
        }

        public void Dispose()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            _advertisementProvider.RewardEarned += OnGameResume;
            _restartPanelView.RestartButtonClicked += OnRestartButtonClicked;
            _gameModel.GameFinished += OnGameFinished;

            _continueAdOfferPanelView.ContinueWithAdButtonClicked += OnContinueWithAdButtonClicked;
            _continueAdOfferPanelView.SkipAdButtonClicked += OnSkipAdButtonClicked;

            _gameRestarter.Restarted += DeactivateRestartPanel;
        }

        private void OnGameResume()
        {
            _gameResumer.Resume();
            DeactivateRestartPanel();
            _continueAdOfferPanelView.SetEnabled(false);
        }

        private void OnSkipAdButtonClicked()
        {
            _advertisementProvider.TryShowInterstitialAdvertisement();
            
            _continueAdOfferPanelView.SetEnabled(false);
            _restartPanelView.SetEnabled(true);
        }

        private void OnContinueWithAdButtonClicked()
        {
            _advertisementProvider.TryShowRewardedAdvertisement();
            
            _continueAdOfferPanelView.SetEnabled(false);
            _restartPanelView.SetEnabled(true);
        }

        private void Unsubscribe()
        {
            _advertisementProvider.RewardEarned -= OnGameResume;

            _gameRestarter.Restarted -= DeactivateRestartPanel;

            _continueAdOfferPanelView.ContinueWithAdButtonClicked -= OnContinueWithAdButtonClicked;
            _continueAdOfferPanelView.SkipAdButtonClicked -= OnSkipAdButtonClicked;

            _gameModel.GameFinished -= OnGameFinished;
            _restartPanelView.RestartButtonClicked -= OnRestartButtonClicked;
        }

        private void OnRestartButtonClicked()
        {
            _gameRestarter.Restart();
        }

        private void OnGameFinished()
        {
            _restartPanelView.ChangeRecordScore(_gameModel.BestScore);
            _restartPanelView.ChangePlayedGamesCount(_gameModel.PlayedGamesCount);

            _continueAdOfferPanelView.SetEnabled(true);
        }

        private void DeactivateRestartPanel()
        {
            _restartPanelView.SetEnabled(false);
        }
    }
}
