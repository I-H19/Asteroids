using System;
using System.Collections.Generic;
using VContainer;

namespace Asteroids
{
    public class GameRestarter : IDisposable
    {
        private IEnumerable<IRestartable> _restartables;

        private GamePresenter _gamePresenter;
        private GamePause _gamePause;
        public event Action Restarted;

        [Inject]
        public void Construct(IEnumerable<IRestartable> restartables, GamePause gamePause, GamePresenter gamePresenter)
        {
            _gamePause = gamePause;
            _restartables = restartables;

            _gamePresenter = gamePresenter;
            _gamePresenter.RestartButtonClicked += OnRestartButtonClicked;
        }

        public void Dispose()
        {
            _gamePresenter.RestartButtonClicked -= OnRestartButtonClicked;
        }

        private void OnRestartButtonClicked()
        {
            foreach (IRestartable restartable in _restartables)
            {
                restartable.Restart();
            }

            Restarted?.Invoke();

            _gamePause.SetPause(false);
        }
    }
}