namespace ResenasApp.Services
{
    public static class ApiConfig
    {
#if ANDROID
        public const string BaseUrl = "http://resenasapp.duckdns.org";
#else
        public const string BaseUrl = "http://localhost:5143/";
#endif
    }
}
