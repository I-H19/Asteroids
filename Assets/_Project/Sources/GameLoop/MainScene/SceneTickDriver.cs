using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace Asteroids
{
    public class SceneTickDriver : ITickable, IFixedTickable, ILateTickable
    {
        private GamePause _gamePause;
        private IEnumerable<ISceneTickable> _sceneTickables;
        private IEnumerable<ISceneFixedTickable> _sceneFixedTickables;
        private IEnumerable<ISceneLateTickable> _sceneLateTickables;

        [Inject]
        public void Construct(
            GamePause gamePause,
            IEnumerable<ISceneTickable> sceneTickables,
            IEnumerable<ISceneFixedTickable> sceneFixedTickables,
            IEnumerable<ISceneLateTickable> sceneLateTickables)
        {
            _gamePause = gamePause;
            _sceneTickables = sceneTickables;
            _sceneFixedTickables = sceneFixedTickables;
            _sceneLateTickables = sceneLateTickables;
        }

        public void Tick()
        {
            if (_gamePause.IsPaused)
            {
                return;
            }

            foreach (ISceneTickable sceneTickable in _sceneTickables)
            {
                sceneTickable.Tick();
            }
        }

        public void FixedTick()
        {
            if (_gamePause.IsPaused)
            {
                return;
            }

            foreach (ISceneFixedTickable fixedTickable in _sceneFixedTickables)
            {
                fixedTickable.FixedTick();
            }
        }

        public void LateTick()
        {
            if (_gamePause.IsPaused)
            {
                return;
            }

            foreach (ISceneLateTickable lateTickable in _sceneLateTickables)
            {
                lateTickable.LateTick();
            }
        }
    }
}
