// Minimal API sketch: daily totals, goals, streaks. Swap the in-memory
// store for SQL (EF Core) when wiring up Azure.
using StepTracker.Core;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var store = new List<DailySteps>(SampleData.Days);

app.MapGet("/api/days", () => Results.Ok(store.OrderBy(d => d.Date)));

app.MapPost("/api/days", (DailySteps day) =>
{
    store.RemoveAll(d => d.Date == day.Date);
    store.Add(day);
    return Results.Created($"/api/days/{day.Date}", day);
});

app.MapGet("/api/goal", () =>
    Results.Ok(AdaptiveGoalEngine.SuggestGoal(store)));

app.MapGet("/api/insights", () =>
    Results.Ok(PatternInsights.Find(store)));

app.Run();
