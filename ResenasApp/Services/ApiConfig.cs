namespace ResenasApp.Services
{
    public static class ApiConfig
    {
#if ANDROID
        public const string BaseUrl = "https://41p28468-7189.usw3.devtunnels.ms/";
#else
        public const string BaseUrl = "http://localhost:5143/";
#endif
    }
}
