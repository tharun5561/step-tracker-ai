using StepTracker.Core;

namespace StepTracker.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Swap SimulatedStepProvider for HealthConnectStepProvider (Android)
        // or HealthKitStepProvider (iOS) when the platform code lands.
        builder.Services.AddSingleton<IStepProvider, SimulatedStepProvider>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}
