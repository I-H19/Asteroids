using System;
using System.Text;
using VContainer;

namespace Asteroids
{
    public class GameHudPresenter : IDisposable, ISceneLateTickable
    {
        private GameModel _gameModel;
        private PlayerStats _playerStats;
        private PlayerHudView _playerHudView;
        private ScoreView _scoreView;
        private bool _isScoreDirty = true;
        private bool _isStatsDirty = true;
        private readonly StringBuilder _hudBuilder = new();

        [Inject]
        public void Construct(GameModel gameModel, GameView gameView, PlayerStats playerStats)
        {
            _gameModel = gameModel;
            _playerStats = playerStats;
            _playerHudView = gameView.PlayerHudView;
            _scoreView = gameView.ScoreView;
        }

        public void Init()
        {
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
        }

        private void Unsubscribe()
        {
            _gameModel.ScoreChanged -= OnScoreChanged;
            _gameModel.StatsChanged -= OnStatsChanged;
        }

        private void OnScoreChanged()
        {
            _isScoreDirty = true;
        }

        private void OnStatsChanged()
        {
            _isStatsDirty = true;
        }
    }
}
