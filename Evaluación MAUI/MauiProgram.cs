using CommunityToolkit.Maui;
using Evaluación_MAUI.Services;
using Evaluación_MAUI.ViewModels;
using Evaluación_MAUI.Views;

namespace Evaluación_MAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<DatabaseService>();

            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<ProductosViewModel>();
            builder.Services.AddTransient<ProductoFormViewModel>();
            builder.Services.AddTransient<ProductoDetailViewModel>();

            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<ProductosPage>();
            builder.Services.AddTransient<ProductoFormPage>();
            builder.Services.AddTransient<ProductoDetailPage>();

            return builder.Build();
        }
    }
}
