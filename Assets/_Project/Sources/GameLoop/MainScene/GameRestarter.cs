using System;
using System.Collections.Generic;
using VContainer;

namespace Asteroids
{
    public class GameRestarter
    {
        private IEnumerable<IRestartable> _restartables;
        public event Action Restarted;

        [Inject]
        public void Construct(IEnumerable<IRestartable> restartables)
        {
            _restartables = restartables;
        }

        public void Restart()
        {
            foreach (IRestartable restartable in _restartables)
            {
                restartable.Restart();
            }

            Restarted?.Invoke();
        }
    }
}