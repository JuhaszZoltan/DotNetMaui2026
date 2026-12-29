using Microsoft.Extensions.Logging;
using TripPlanner.Pages;
using TripPlanner.Services;
using TripPlanner.ViewModels;

namespace TripPlanner;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Az adattárakból és a szolgáltatásból egyetlen példány van, minden ViewModel ugyanazt
        // kapja.
        builder.Services.AddSingleton<DestinationStore>();
        builder.Services.AddSingleton<TripStore>();
        builder.Services.AddSingleton<WeatherService>();

        // Oldalból és ViewModelből minden kérésre új példány készül.
        builder.Services.AddTransient<DestinationsViewModel>();
        builder.Services.AddTransient<DestinationDetailsViewModel>();
        builder.Services.AddTransient<TripsViewModel>();

        builder.Services.AddTransient<DestinationsPage>();
        builder.Services.AddTransient<DestinationDetailsPage>();
        builder.Services.AddTransient<TripsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
