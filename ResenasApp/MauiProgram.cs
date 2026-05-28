using Microsoft.Extensions.Logging;
using ResenasApp.Services;
using ResenasApp.ViewModels;
using CommunityToolkit.Maui;
using ResenasApp.Views;

namespace ResenasApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
    .UseMauiApp<App>()
    .UseMauiCommunityToolkit(options =>
    {
        options.SetShouldEnableSnackbarOnWindows(true);
    })
    .ConfigureFonts(fonts =>
    {
        fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
    });

//#if DEBUG
//            builder.Logging.AddDebug();
//#endif

            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<ResenasService>();
            builder.Services.AddSingleton<FotosService>();

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri("http://resenasapp.duckdns.org")
            });

            builder.Services.AddSingleton<AuthViewModel>();
            builder.Services.AddSingleton<ResenasViewModel>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegistroPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<AgregarResenaPage>();
            builder.Services.AddTransient<EditarResenaPage>();

            var app = builder.Build();
            App.Services = app.Services;
            return app;
        }
    }
}
