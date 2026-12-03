namespace StepTracker.Core;

/// <summary>
/// Adaptive goal engine: learns the user's baseline from recent history and
/// sets a stretch-but-reachable goal, eases it after a sudden drop, and
/// tracks streaks with a weekly recovery day. Pure C# — no cloud call.
/// </summary>
public static class AdaptiveGoalEngine
{
    public const int BaselineWindowDays = 14;
    public const double StretchFactor = 1.10;
    public const double DropThreshold = 0.60; // 3-day avg below 60% of baseline
    public const double EasedFactor = 0.80;

    /// <summary>
    /// Baseline = median of the last 14 days that have data. Median (not mean)
    /// so one 20k-step hike day or one sick day doesn't drag the goal around.
    /// Returns 0 when there is no history yet — caller should fall back to 7,500.
    /// </summary>
    public static int ComputeBaseline(IEnumerable<DailySteps> history)
    {
        var steps = history
            .Where(d => d.HasData)
            .OrderByDescending(d => d.Date)
            .Take(BaselineWindowDays)
            .Select(d => d.Steps)
            .OrderBy(s => s)
            .ToArray();
        if (steps.Length == 0) return 0;
        return steps.Length % 2 == 1
            ? steps[steps.Length / 2]
            : (steps[steps.Length / 2 - 1] + steps[steps.Length / 2]) / 2;
    }

    public static GoalSuggestion SuggestGoal(IEnumerable<DailySteps> history)
    {
        var baseline = ComputeBaseline(history);
        if (baseline == 0)
            return new GoalSuggestion(7500, 0, false,
                "No history yet — starting at 7,500 while a baseline is learned.");

        var recent = history.Where(d => d.HasData)
            .OrderByDescending(d => d.Date).Take(3).ToArray();
        if (recent.Length == 3 && recent.Average(d => d.Steps) < baseline * DropThreshold)
        {
            var eased = RoundToNearest250((int)(baseline * EasedFactor));
            return new GoalSuggestion(eased, baseline, true,
                $"Steps dropped sharply over the last 3 days (avg {(int)recent.Average(d => d.Steps)} vs baseline {baseline}) — goal eased to {eased} until activity recovers.");
        }

        var goal = RoundToNearest250((int)(baseline * StretchFactor));
        return new GoalSuggestion(goal, baseline, false,
            $"Baseline (median of last {BaselineWindowDays} days) is {baseline} — goal set 10% above it.");
    }

    /// <summary>
    /// Streak: consecutive days at or above goal, allowing one "recovery day"
    /// (below goal) per 7-day window without breaking the streak.
    /// </summary>
    public static StreakResult ComputeStreak(IReadOnlyList<DailySteps> history, int goal)
    {
        var streak = 0;
        var recoveryUsed = 0;
        foreach (var day in history.OrderByDescending(d => d.Date))
        {
            if (!day.HasData) break; // unknown day ends the countable streak
            if (day.Steps >= goal) { streak++; continue; }
            if (recoveryUsed == 0) { recoveryUsed++; streak++; continue; }
            break;
        }
        return new StreakResult(streak, recoveryUsed);
    }

    internal static int RoundToNearest250(int value) =>
        (int)Math.Round(value / 250.0) * 250;
}
