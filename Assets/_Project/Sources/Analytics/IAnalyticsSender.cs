namespace Asteroids.Sources
{
    public interface IAnalyticsSender
    {
        public void SendStartGameEvent();
        public void SendEndGameEvent(int shotsFired, int laserUses, int asteroidsDestroyed, int ufosDestroyed);
        public void SendLaserUseEvent();
    }
}