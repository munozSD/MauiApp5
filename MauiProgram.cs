using Microsoft.Extensions.Logging;
using MauiApp5.Services;   // IMPORTANTE: agrega este using para encontrar IAlumnoService y AlumnoService

namespace MauiApp5
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Blazor WebView
            builder.Services.AddMauiBlazorWebView();

            // 👇 Registro del servicio
            builder.Services.AddScoped<IAlumnoService, AlumnoService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
