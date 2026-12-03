namespace StepTracker.Core;

/// <summary>One day of step data. Missing days are simply absent — never zero.</summary>
public sealed record DailySteps(DateOnly Date, int Steps, bool HasData = true);

/// <summary>What the AI engine suggests for today, and why.</summary>
public sealed record GoalSuggestion(
    int SuggestedGoal,
    int Baseline,
    bool Eased,
    string Reason);

/// <summary>A plain-language, actionable insight (not just a chart).</summary>
public sealed record Insight(string Text, string SuggestedAction);

/// <summary>Streak state with one recovery day per week allowed.</summary>
public sealed record StreakResult(int CurrentStreakDays, int RecoveryDaysUsedThisWeek);
