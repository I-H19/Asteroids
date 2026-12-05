using System;
using System.Text;
using VContainer;

namespace Asteroids
{
    public class GamePresenter : IDisposable, ISceneLateTickable
    {
        private GameModel _gameModel;
        private PlayerHudView _playerHudView;
        private ScoreView _scoreView;
        private GameOverView _gameOverView;
        private bool _isScoreDirty = true;
        private bool _isStatsDirty = true;
        private readonly StringBuilder _hudBuilder = new();
        private PlayerStats _playerStats;
        public event Action RestartButtonClicked;


        [Inject]
        public void Construct(GameModel gameModel, GameView gameView, PlayerStats playerStats)
        {
            _playerStats = playerStats;
            _gameModel = gameModel;
            _playerHudView = gameView.PlayerHudView;
            _scoreView = gameView.ScoreView;
            _gameOverView = gameView.GameOverView;

            Subscribe();
        }

        public void Dispose()
        {
            Unsubscribe();
        }

        public void LateTick()
        {
            if (_isScoreDirty)
            {
                _scoreView.ChangeScore(_gameModel.Score);
                _isScoreDirty = false;
            }

            if (_isStatsDirty)
            {
                _hudBuilder.Clear();

                _hudBuilder.AppendLine($"Coords: {_playerStats.PlayerPosition}");
                _hudBuilder.AppendLine($"Angle: {_playerStats.Angle}");
                _hudBuilder.AppendLine($"Speed: {_playerStats.Speed}");
                _hudBuilder.AppendLine($"LaserAmmo: {_playerStats.TotalAmmo}/{_playerStats.MaxChargesNumber}");
                _hudBuilder.AppendLine($"LaserReloadTime: {_playerStats.ReloadingTime}");
                _hudBuilder.AppendLine($"LaserCooldown: {_playerStats.ShootingCooldown}");
                _playerHudView.ChangeHUDStats(_hudBuilder.ToString());

                _isStatsDirty = false;
            }
        }

        private void Subscribe()
        {
            _gameModel.ScoreChanged += OnScoreChanged;
            _gameModel.StatsChanged += OnStatsChanged;

            _gameModel.GameFinished += OnGameFinished;
            _gameOverView.RestartButtonClicked += OnRestartButtonClicked;
        }

        private void Unsubscribe()
        {
            _gameModel.ScoreChanged -= OnScoreChanged;
            _gameModel.StatsChanged -= OnStatsChanged;

            _gameModel.GameFinished -= OnGameFinished;
            _gameOverView.RestartButtonClicked -= OnRestartButtonClicked;
        }

        private void OnRestartButtonClicked()
        {
            DeactivateRestartPanel();
            RestartButtonClicked?.Invoke();
        }

        private void OnScoreChanged()
        {
            _isScoreDirty = true;
        }

        private void OnStatsChanged()
        {
            _isStatsDirty = true;
        }

        private void OnGameFinished()
        {
            _gameOverView.ChangeRecordScore(_gameModel.BestScore);
            _gameOverView.ChangePlayedGamesCount(_gameModel.PlayedGamesCount);

            _gameOverView.SetRestartPanelEnabled(true);
        }

        private void DeactivateRestartPanel()
        {
            _gameOverView.SetRestartPanelEnabled(false);
        }
    }
}