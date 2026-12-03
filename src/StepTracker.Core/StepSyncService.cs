namespace StepTracker.Core;

/// <summary>
/// Pulls daily totals from any <see cref="IStepProvider"/> (Health Connect on
/// Android, HealthKit on iOS, simulated on desktop) into local history.
/// Platform-agnostic on purpose: the provider owns all OS calls, this owns
/// merging. A null from the provider means "no data" — it is never stored as
/// zero and never overwrites a day we already have. A value upserts that date.
/// </summary>
public sealed class StepSyncService
{
    private readonly IStepProvider _provider;

    public StepSyncService(IStepProvider provider) => _provider = provider;

    /// <summary>
    /// Syncs the last <paramref name="daysBack"/> days ending at
    /// <paramref name="today"/> (defaults to today). Returns the merged
    /// history plus counts of what changed.
    /// </summary>
    public async Task<SyncResult> SyncAsync(
        IReadOnlyList<DailySteps> existing,
        int daysBack = 14,
        DateOnly? today = null,
        CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(daysBack, 1);

        var end = today ?? DateOnly.FromDateTime(DateTime.Today);
        var merged = existing.ToDictionary(d => d.Date, d => d);
        var fetched = 0;
        var updated = 0;
        var noData = 0;

        for (var i = daysBack - 1; i >= 0; i--)
        {
            var date = end.AddDays(-i);
            var steps = await _provider.GetStepsAsync(date, ct);
            if (steps is null)
            {
                noData++;
                continue;
            }

            fetched++;
            if (!merged.TryGetValue(date, out var current) || current.Steps != steps.Value)
            {
                merged[date] = new DailySteps(date, steps.Value);
                updated++;
            }
        }

        var history = merged.Values.OrderBy(d => d.Date).ToArray();
        return new SyncResult(history, fetched, updated, noData);
    }
}

/// <summary>Merged history after a sync, plus what the sync actually did.</summary>
public sealed record SyncResult(
    IReadOnlyList<DailySteps> History,
    int DaysFetched,
    int DaysUpdated,
    int DaysWithNoData);
