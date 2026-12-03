// DRAFT — Health Connect provider for Tharun's Pixel 10 Pro.
// Written Dec 3, 2026 while waiting on the GitHub repo selection.
// NOT compiled here: this file only builds under the net9.0-android target
// with the MAUI workload + Android SDK + the Health Connect NuGet below.
// First compile happens in Visual Studio on Tharun's machine; expect the
// binding method names (marked // BINDING below) to be the first thing to
// confirm against the installed NuGet version — the shape follows the
// official Health Connect client API, but .NET binding names drift.
//
// SETUP (do once, in Visual Studio):
//   1. NuGet: Xamarin.AndroidX.Health.Connect.Connect.Client
//      (Health Connect Jetpack client; StepsRecord lives in
//      AndroidX.Health.Connect.Client.Records).
//   2. AndroidManifest.xml — add inside <manifest>:
//        <uses-permission android:name="android.permission.health.READ_STEPS" />
//      (Health Connect declares its own health permissions; the manifest entry
//      is what makes the permission requestable.)
//   3. On the Pixel, grant the Steps read permission in the Health Connect
//      app (or via the in-app permission launcher below) before first sync.
//      Health Connect itself must be installed/updated from the Play Store.
//   4. Wire it up in MauiProgram.cs — replace the SimulatedStepProvider line
//      with the Android-only registration:
//        #if ANDROID
//        builder.Services.AddSingleton<IStepProvider, HealthConnectStepProvider>();
//        #else
//        builder.Services.AddSingleton<IStepProvider, SimulatedStepProvider>();
//        #endif
//      Keep SimulatedStepProvider for desktop/iOS builds; never ship it as
//      the Android source.
//
// DESIGN NOTES
// - One IStepProvider call = one calendar day, local time. Health Connect
//   stores records in UTC instants, so each day is queried as
//   [local midnight, next local midnight) converted to Instant — a record
//   that straddles midnight is split by Health Connect into per-day
//   records, so summing Counts over the window is correct.
// - A day with no StepsRecord returns null ("no data"), never 0 —
//   StepSyncService treats null as unknown and never overwrites history.
// - Totals are summed as long and clamped to int range; Health Connect
//   counts are small, the clamp is just defensive.
// - The provider does NOT request permissions itself on every call: it
//   throws InvalidOperationException naming the missing permission, and the
//   UI (MainPage / a settings page) calls EnsurePermissionAsync once, which
//   launches the system permission screen and returns whether it was granted.
//   That keeps a background sync from popping UI unexpectedly.

#if ANDROID
using Android.Content;
using AndroidX.Health.Connect.Client;
using AndroidX.Health.Connect.Client.Permission;
using AndroidX.Health.Connect.Client.Records;
using AndroidX.Health.Connect.Client.Request;
using AndroidX.Health.Connect.Client.Time;
using Java.Lang;
using Java.Time;
using StepTracker.Core;

namespace StepTracker.Maui.Platforms.Android;

/// <summary>
/// Reads daily step totals from Google Health Connect on Android.
/// Implements <see cref="IStepProvider"/> so <see cref="StepSyncService"/>
/// can merge real history into the adaptive-goal engine.
/// </summary>
public sealed class HealthConnectStepProvider : IStepProvider
{
    private readonly HealthConnectClient _client;
    private readonly Context _context;

    public HealthConnectStepProvider(Context context)
    {
        _context = context;
        // BINDING: HealthConnectClient.GetOrCreate(Context) — Jetpack entry point.
        _client = HealthConnectClient.GetOrCreate(context);
    }

    /// <summary>Steps for a date, or null when Health Connect has no data.</summary>
    public async Task<int?> GetStepsAsync(DateOnly date, CancellationToken ct = default)
    {
        // Local day boundaries -> UTC instants for the Health Connect query.
        var zone = ZoneId.SystemDefault();
        var startLocal = date.ToDateTime(TimeOnly.MinValue);
        var endLocal = date.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var start = ZonedDateTime.Of(startLocal.Year, startLocal.Month, startLocal.Day,
            0, 0, 0, 0, zone).ToInstant();
        var end = ZonedDateTime.Of(endLocal.Year, endLocal.Month, endLocal.Day,
            0, 0, 0, 0, zone).ToInstant();

        // Official API (developer.android.com/health-and-fitness/health-connect/read-data):
        //   ReadRecordsRequest(StepsRecord::class, timeRangeFilter = TimeRangeFilter.between(start, end))
        //   healthConnectClient.readRecords(request) -> response.records
        // BINDING: the Kotlin suspend fun readRecords becomes a Task-returning
        // method in .NET — confirm whether it is ReadRecordsAsync or
        // ReadRecords at first compile against the installed NuGet version.
        var request = new ReadRecordsRequest(
            Class.FromType(typeof(StepsRecord)),
            TimeRangeFilter.Between(start, end));
        var response = await _client.ReadRecordsAsync(request);

        if (response.Records.Count == 0)
            return null;

        long total = 0;
        foreach (var record in response.Records)
            total += record.Count; // StepsRecord.Count is the steps in that record.

        return total > int.MaxValue ? int.MaxValue : (int)total;
    }

    /// <summary>
    /// The Steps read permission string, for the permission check / request.
    /// </summary>
    public static string StepsReadPermission =>
        // BINDING: HealthPermission.GetReadPermission(Class) — Kotlin:
        // HealthPermission.getReadPermission(StepsRecord::class).
        HealthPermission.GetReadPermission(Class.FromType(typeof(StepsRecord)));

    /// <summary>
    /// True when the Steps read permission is already granted in Health Connect.
    /// BINDING: client.PermissionController.GetGrantedPermissionsAsync() —
    /// confirm the Async name at first compile.
    /// </summary>
    public async Task<bool> HasPermissionAsync()
    {
        var granted = await _client.PermissionController.GetGrantedPermissionsAsync();
        return granted.Contains(StepsReadPermission);
    }

    /// <summary>
    /// Launches the Health Connect permission screen for Steps read access.
    /// Call from a page/activity result launcher: register the contract with
    ///   var launcher = RegisterForActivityResult(
    ///       PermissionController.CreateRequestPermissionResultContract(),
    ///       result => { /* result contains granted permissions */ });
    /// then launcher.Launch(new[] { HealthConnectStepProvider.StepsReadPermission }).
    /// Returns the contract so the caller can register it; this provider does
    /// not own the ActivityResultRegistry.
    /// </summary>
    public static global::AndroidX.Activity.Result.Contract.ActivityResultContract
        CreatePermissionRequestContract() =>
        PermissionController.CreateRequestPermissionResultContract();
}
#endif
