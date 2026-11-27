namespace VisionLearn
{
    public static class AppConfig
    {
        public const int ServerPort = 5080;

        public static string ServerAddress =>
            DeviceInfo.Platform == DevicePlatform.Android
                ? $"http://10.0.2.2:{ServerPort}/"
                : $"http://localhost:{ServerPort}/";

        public const double LowConfidenceThreshold = 0.30;
        public const double HighConfidenceThreshold = 0.70;
    }
}
