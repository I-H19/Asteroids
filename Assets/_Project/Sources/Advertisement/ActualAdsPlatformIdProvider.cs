namespace Asteroids
{
    public class ActualAdsPlatformIdProvider
    {
        public string GetAppId()
        {
#if UNITY_ANDROID
                    return LevelPlayAppIds.ANDROID_APP_ID;
#elif UNITY_STANDALONE_WIN
            return LevelPlayAppIds.ANDROID_APP_ID;
#elif UNITY_IOS
                return LevelPlayAppIds.IOS_APP_ID;
#endif
        }
    }
}