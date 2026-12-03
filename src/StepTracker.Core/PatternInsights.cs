namespace StepTracker.Core;

/// <summary>Weekday / time-of-day pattern spotting, in plain language.</summary>
public static class PatternInsights
{
    /// <summary>
    /// Finds the user's weakest weekday vs their overall average and suggests
    /// one specific fix. Returns empty when there isn't enough history.
    /// Needs at least 14 days with data and at least 2 samples per weekday.
    /// </summary>
    public static IReadOnlyList<Insight> Find(IReadOnlyList<DailySteps> history)
    {
        var withData = history.Where(d => d.HasData).ToArray();
        if (withData.Length < 14) return Array.Empty<Insight>();

        var overall = withData.Average(d => d.Steps);
        var byWeekday = withData
            .GroupBy(d => d.Date.DayOfWeek)
            .Where(g => g.Count() >= 2)
            .Select(g => (Day: g.Key, Avg: g.Average(d => d.Steps)))
            .OrderBy(x => x.Avg)
            .ToArray();
        if (byWeekday.Length == 0) return Array.Empty<Insight>();

        var weakest = byWeekday[0];
        if (weakest.Avg >= overall * 0.85) return Array.Empty<Insight>();

        var pct = (int)Math.Round((1 - weakest.Avg / overall) * 100);
        return new[]
        {
            new Insight(
                $"You walk about {pct}% less on {weakest.Day}s " +
                $"({(int)weakest.Avg:N0} vs your {(int)overall:N0} average).",
                $"Try a 15-minute walk between meetings on {weakest.Day}s — " +
                "one short loop is enough to close most of the gap.")
        };
    }
}
