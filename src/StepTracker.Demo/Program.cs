// Demo: runs the AI goal engine + pattern insights over the 14 sample days
// and prints what the app would show. Delete or keep as a smoke test.
using StepTracker.Core;

// First: prove the sync path — pull the same 14 days from the provider into
// an empty history, exactly as the phone app will do with Health Connect.
var sync = new StepSyncService(new SimulatedStepProvider());
var result = await sync.SyncAsync(Array.Empty<DailySteps>(), daysBack: 14, today: SampleData.End);
Console.WriteLine($"Sync: fetched {result.DaysFetched} days, updated {result.DaysUpdated}, " +
                  $"no data for {result.DaysWithNoData} — history now {result.History.Count} days.");

var days = result.History;
Console.WriteLine($"History: {days.Count} days, {days.First().Date} – {days.Last().Date}");
Console.WriteLine($"Today ({days.Last().Date}): {days.Last().Steps:N0} steps");

var suggestion = AdaptiveGoalEngine.SuggestGoal(days);
Console.WriteLine();
Console.WriteLine($"Baseline (median): {suggestion.Baseline:N0}");
Console.WriteLine($"Suggested goal:    {suggestion.SuggestedGoal:N0}" + (suggestion.Eased ? "  (EASED — recent drop detected)" : ""));
Console.WriteLine($"Why: {suggestion.Reason}");

var streak = AdaptiveGoalEngine.ComputeStreak(days, suggestion.SuggestedGoal);
Console.WriteLine($"Streak at this goal: {streak.CurrentStreakDays} days (recovery days used: {streak.RecoveryDaysUsedThisWeek})");

var insights = PatternInsights.Find(days);
Console.WriteLine();
foreach (var insight in insights)
{
    Console.WriteLine($"Insight: {insight.Text}");
    Console.WriteLine($"Fix:     {insight.SuggestedAction}");
}
if (insights.Count == 0) Console.WriteLine("No strong weekday pattern in this sample.");
