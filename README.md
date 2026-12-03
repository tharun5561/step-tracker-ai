# Step Tracker AI — starter prototype

Built from Tharun's Dec 2, 2026 question: "How do I develop an app to track my daily steps using AI?"
No decision to build a prototype was made — this starter is prepared so he can
say yes or no with something concrete in front of him, not a commitment.
It is a working starter, not a finished app: the AI goal engine is real, runnable
logic; the phone sync is an abstraction with a simulated provider so it runs on
desktop before the Health Connect / HealthKit platform code is wired in.

## Stack (matches Tharun's stack)

- **.NET MAUI** — one codebase, iOS + Android (`src/StepTracker.Maui`)
- **ASP.NET Core minimal API + SQL** — daily totals, goals, streaks (`src/StepTracker.Api`)
- **Step data from the OS, not a home-made pedometer** — Apple HealthKit on iOS,
  Google Health Connect on Android. They already fuse accelerometer / gyroscope /
  GPS and handle battery drain.
- **AI engine in plain C#** (`src/StepTracker.Core`) — no cloud call needed for
  v1; a chat coach can call it later with the user's actual day / calendar / weather.

## What the AI engine does (the part that earns its place)

1. **Adaptive goal, not a flat 10,000.** Baseline = median of the last 14 days
   that actually have data (missing days are unknown, never zero). Suggested
   goal = baseline × 1.10, rounded to the nearest 250.
   Example (verified with the sample in `SampleData.cs`): 14 days with median
   9,000 → suggested goal 10,000.
2. **Pattern spotting.** Weekday averages — e.g. "you walk ~40% less on
   Tuesdays" — returned as plain-language insights with a specific fix.
3. **Anomaly / easing, not shaming.** If the last 3 days average < 60% of
   baseline, the engine flags a possible illness / schedule change and eases
   the goal to 80% of baseline until activity recovers.
4. **Streaks with a recovery day.** One low day a week doesn't kill the streak.

## Build order (from the Dec 2 plan)

1. Week 1 — step sync + daily totals + basic goal (this starter: core engine +
   simulated provider + MAUI shell)
2. Week 2 — history charts, streaks, notifications
3. Week 3–4 — AI goal-setting and pattern insights (engine is here; wire it to
   real history)
4. Month 2 — coach chat + route suggestions

## How to run it

Requires the .NET 9 SDK + MAUI workload on your own machine. **Verified Dec 2,
2026 in this environment (SDK 9.0.321 installed at `~/.dotnet`):**
`StepTracker.Core` builds clean (0 warnings, 0 errors); the new
`StepTracker.Demo` console runs and prints baseline 9,000 → suggested goal
10,000 over the 14 sample days; `StepTracker.Api` starts and answers
`GET /api/goal` with that same 10,000 goal and `GET /api/days` with the
history. The MAUI app itself was not compiled here (needs the MAUI workload
+ Android SDK) — open it in Visual Studio on your machine.

On a machine with the SDK:

```bash
dotnet workload install maui
dotnet build src/StepTracker.Core/StepTracker.Core.csproj
dotnet run --project src/StepTracker.Demo   # smoke test: goal engine on sample data
dotnet run --project src/StepTracker.Api
# MAUI: open src/StepTracker.Maui/StepTracker.Maui.csproj in Visual Studio
# and run on your Pixel 10 Pro (Android) — Health Connect is the data source there.
```

On Android, the real provider is `HealthConnectStepProvider` (drafted Dec 3,
2026 in `src/StepTracker.Maui/Platforms/Android/HealthConnectStepProvider.cs` —
not yet compiled here; needs the MAUI workload + Android SDK + the
`Xamarin.AndroidX.Health.Connect.Connect.Client` NuGet, plus the
`android.permission.health.READ_STEPS` manifest entry and a Steps read grant
in Health Connect on the Pixel; first compile on Tharun's machine, binding
method names to confirm — see the file header). On iOS, the equivalent is
`HealthKitStepProvider` using `HKHealthStore` / `HKQuantityTypeIdentifier.StepCount`.
Both are marked TODO with the exact API surface — do not ship the simulated provider.

## Files

- `src/StepTracker.Core/Models.cs` — `DailySteps`, `GoalSuggestion`, `Insight`
- `src/StepTracker.Core/AdaptiveGoalEngine.cs` — baseline, goal, drop detection, streaks
- `src/StepTracker.Core/PatternInsights.cs` — weekday / time-of-day patterns
- `src/StepTracker.Core/StepProviders.cs` — `IStepProvider`, simulated provider,
  Health Connect / HealthKit stubs
- `src/StepTracker.Core/SampleData.cs` — 14 sample days (median 9,000)
- `src/StepTracker.Demo/` — console smoke test for the engine (added Dec 2)
- `src/StepTracker.Maui/` — app shell: `MauiProgram.cs`, `App.xaml(.cs)`,
  `MainPage.xaml(.cs)` showing today, goal, progress and the top insight
- `src/StepTracker.Api/Program.cs` — minimal API: `GET /api/days`, `POST /api/days`, `GET /api/goal`, `GET /api/insights`

## Next decision for Tharun

Say which first: (a) run this on your Pixel via Health Connect, (b) add the
ASP.NET Core + Azure backend with push nudges, or (c) add the conversational
coach ("I'm at 4,200 steps at 3 PM — what gets me to 8,000 by dinner?").
