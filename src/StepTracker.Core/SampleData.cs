namespace StepTracker.Core;

/// <summary>14 sample days. Median = 9,000 → engine suggests 10,000.</summary>
public static class SampleData
{
    public static readonly DateOnly End = new(2026, 12, 1);

    public static IReadOnlyList<DailySteps> Days { get; } = Build();

    private static IReadOnlyList<DailySteps> Build()
    {
        int[] steps = { 8200, 9100, 7800, 10200, 6500, 9800, 11000,
                        8700, 9300, 7600, 10500, 8900, 9700, 8400 };
        // Oldest first: Nov 18 – Dec 1, 2026.
        return steps.Select((s, i) => new DailySteps(End.AddDays(i - 13), s))
                    .ToArray();
    }
}
