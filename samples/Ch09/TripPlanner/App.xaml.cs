using Microsoft.Extensions.DependencyInjection;

namespace TripPlanner;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // 9.5 feladat: az app ablaka. A méretnek csak asztali gépen van értelme.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        Window window = new(new AppShell());

        window.Title = "Kirándulástervező";

        if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
        {
            window.Width = 1100;
            window.Height = 720;
            window.MinimumWidth = 380;
            window.MinimumHeight = 500;
        }

        return window;
    }
}
