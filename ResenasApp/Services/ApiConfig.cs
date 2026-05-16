namespace ResenasApp.Services
{
    public static class ApiConfig
    {
#if ANDROID
        public const string BaseUrl = "http://10.0.2.2:5143/";
#else
        public const string BaseUrl = "http://localhost:5143/";
#endif
    }
}
