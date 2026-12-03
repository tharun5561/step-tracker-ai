using StepTracker.Core;

namespace StepTracker.Maui;

public partial class MainPage : ContentPage
{
    private readonly IStepProvider _steps;

    public MainPage(IStepProvider steps)
    {
        InitializeComponent();
        _steps = steps;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e) => await RefreshAsync();

    private async Task RefreshAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var stepsToday = await _steps.GetStepsAsync(today) ?? 0;
        var history = SampleData.Days.ToList(); // replace with API / local store
        var goal = AdaptiveGoalEngine.SuggestGoal(history);
        var insights = PatternInsights.Find(history);

        StepsLabel.Text = $"{stepsToday:N0} steps";
        GoalLabel.Text = $"Goal: {goal.SuggestedGoal:N0}  •  {goal.Reason}";
        ProgressBar.Progress = goal.SuggestedGoal == 0 ? 0 :
            Math.Min(1, stepsToday / (double)goal.SuggestedGoal);
        InsightLabel.Text = insights.Count > 0
            ? $"{insights[0].Text} {insights[0].SuggestedAction}"
            : "Not enough history yet for a pattern — keep walking.";
    }
}
