using System;
using VContainer;

namespace Asteroids
{
    public class GameAnalyticsTracker : IDisposable
    {
        private IAnalyticsSender _sender;
        private GameRestarter _gameRestarter;
        private GameFinisher _gameFinisher;
        private Player _player;
        private GameAnalyticsData _gameAnalyticsData;

        public void Init()
        {
            _gameRestarter.Restarted += _sender.SendStartGameEvent;
            _gameFinisher.Finished += OnEndGameEvent;
            _player.LaserUsed += _sender.SendLaserUseEvent;

            _sender.SendStartGameEvent();
        }


        [Inject]
        private void Construct(
            IAnalyticsSender sender,
            GameFinisher gameFinisher,
            GameRestarter gameRestarter,
            Player player,
            GameAnalyticsData gameAnalyticsData)
        {
            _sender = sender;
            _gameFinisher = gameFinisher;
            _gameRestarter = gameRestarter;
            _player = player;
            _gameAnalyticsData = gameAnalyticsData;
        }

        public void Dispose()
        {
            _gameRestarter.Restarted -= _sender.SendStartGameEvent;
            _gameFinisher.Finished -= OnEndGameEvent;
            _player.LaserUsed -= _sender.SendLaserUseEvent;
        }

        private void OnEndGameEvent()
        {
            _sender.SendEndGameEvent(
                _gameAnalyticsData.ShotsFired,
                _gameAnalyticsData.LaserUses,
                _gameAnalyticsData.AsteroidsDestroyed,
                _gameAnalyticsData.UfosDestroyed);
        }
    }
}