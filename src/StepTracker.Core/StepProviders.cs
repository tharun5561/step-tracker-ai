namespace StepTracker.Core;

/// <summary>How the app gets steps. The app never builds its own pedometer.</summary>
public interface IStepProvider
{
    /// <summary>Steps for a date, or null when the OS has no data for that day.</summary>
    Task<int?> GetStepsAsync(DateOnly date, CancellationToken ct = default);
}

/// <summary>
/// Desktop / test provider: returns the sample history so the UI and engine
/// can be exercised without a phone. NEVER ship this as the real source.
/// </summary>
public sealed class SimulatedStepProvider : IStepProvider
{
    public Task<int?> GetStepsAsync(DateOnly date, CancellationToken ct = default)
    {
        var day = SampleData.Days.FirstOrDefault(d => d.Date == date);
        return Task.FromResult<int?>(day?.Steps);
    }
}

// Android (Tharun's Pixel 10 Pro): HealthConnectStepProvider — drafted Dec 3,
// 2026 in src/StepTracker.Maui/Platforms/Android/HealthConnectStepProvider.cs.
// Not compiled yet (needs MAUI workload + Android SDK + Health Connect NuGet);
// first compile on Tharun's machine. See that file's header for setup steps.

// TODO (iOS): HealthKitStepProvider.
// Use HKHealthStore + HKQuantityTypeIdentifier.StepCount with an
// HKStatisticsCollectionQuery for daily totals. Request authorization first.
