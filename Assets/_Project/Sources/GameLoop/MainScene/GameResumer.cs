using VContainer;

namespace Asteroids
{
    public class GameResumer
    {
        private Player _player;
        private GamePause _gamePause;

        [Inject]
        public void Construct(Player player, GamePause gamePause)
        {
            _player = player;
            _gamePause = gamePause;
        }

        public void Resume()
        {
            _player.RestoreHealth();
            _gamePause.SetPause(false);
        }
    }
}
