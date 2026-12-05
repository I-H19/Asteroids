using Firebase.Analytics;

namespace Asteroids.Sources
{
    public class FirebaseAnalyticsSender : IAnalyticsSender
    {
        public void SendStartGameEvent()
        {
            FirebaseAnalytics.LogEvent(AnalyticsEventNames.GAME_STARTED);
        }

        public void SendEndGameEvent(int shotsFired, int laserUses, int asteroidsDestroyed, int ufosDestroyed)
        {
            FirebaseAnalytics.LogEvent(
                AnalyticsEventNames.GAME_ENDED,
                new Parameter(AnalyticsParameterNames.ASTEROIDS_DESTROYED, asteroidsDestroyed),
                new Parameter(AnalyticsParameterNames.UFOS_DESTROYED, ufosDestroyed),
                new Parameter(AnalyticsParameterNames.SHOTS_FIRED, shotsFired),
                new Parameter(AnalyticsParameterNames.LASER_USES, laserUses));
        }

        public void SendLaserUseEvent()
        {
            FirebaseAnalytics.LogEvent(AnalyticsEventNames.LASER_USED);
        }
    }
}