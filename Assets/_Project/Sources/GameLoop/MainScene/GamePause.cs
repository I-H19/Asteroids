using System;
using System.Collections.Generic;
using VContainer;

namespace Asteroids
{
    public class GamePause : IDisposable
    {
        private IEnumerable<IPausable> _pausables;
        private GameRestarter _gameRestarter;

        public bool IsPaused { get; private set; }

        [Inject]
        public void Construct(IEnumerable<IPausable> pausables, GameRestarter gameRestarter)
        {
            _pausables = pausables;
            _gameRestarter = gameRestarter;

            _gameRestarter.Restarted += OnRestart;
        }


        public void SetPause(bool pause)
        {
            IsPaused = pause;

            if (pause)
            {
                foreach (IPausable pausable in _pausables)
                {
                    pausable.Pause();
                }
            }
            else
            {
                foreach (IPausable pausable in _pausables)
                {
                    pausable.Unpause();
                }
            }
        }

        public void Dispose()
        {
            _gameRestarter.Restarted -= OnRestart;
        }

        private void OnRestart()
        {
            SetPause(false);
        }
    }
}
