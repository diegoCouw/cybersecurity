using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Agenda;
using CyberAcademy.Application.Gamification;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Dashboard;

public sealed record ModuleProgress(string ModuleId, string Title, int Completed, int Total)
{
    public double Fraction => Total == 0 ? 0 : (double)Completed / Total;
    public bool IsComplete => Total > 0 && Completed == Total;
}

public sealed record CertificationProgress(string Code, string StepTitle, ProgressStatus Status);

public sealed record RecentAchievement(string Title, DateTimeOffset CompletedAt, int Xp);

public sealed record SkillProgress(string SkillId, string Name, int Completed, int Total)
{
    public double Fraction => Total == 0 ? 0 : (double)Completed / Total;
}

public sealed record RecommendedStep(ModuleStep Step, string ModuleTitle, string Reason);

public sealed record DashboardModel(
    LevelInfo Level,
    int TotalXp,
    int WeeklyStreak,
    int CompletedModules,
    int TotalModules,
    IReadOnlyList<ModuleProgress> Modules,
    IReadOnlyList<SkillProgress> Skills,
    IReadOnlyList<CertificationProgress> Certifications,
    IReadOnlyList<RecentAchievement> Recent,
    RecommendedStep? Recommended,
    WeeklyGoal WeeklyGoal,
    AgendaSession? NextSession);

public interface ISkillCatalog
{
    Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken ct = default);
}

public sealed class DashboardService(
    ICatalogRepository catalog,
    IProgressRepository progress,
    ISkillCatalog skills,
    AgendaService agenda,
    IClock clock)
{
    public async Task<DashboardModel> GetAsync(CancellationToken ct = default)
    {
        var modules = await catalog.GetModulesAsync(ct);
        var steps = await catalog.GetStepsAsync(ct);
        var all = await progress.GetAllAsync(ct);
        var skillList = await skills.GetSkillsAsync(ct);

        ProgressStatus StatusOf(ModuleStep s) => all.TryGetValue(s.Id, out var p) ? p.Status : ProgressStatus.NotStarted;

        var totalXp = steps.Sum(s => XpCalculator.XpFor(s, all.GetValueOrDefault(s.Id)));
        var level = LevelCatalog.For(totalXp);

        var today = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var activity = all.Values
            .Where(p => p.Status == ProgressStatus.Completed && p.CompletedAt is not null)
            .Select(p => DateOnly.FromDateTime(p.CompletedAt!.Value.UtcDateTime));
        var streak = StreakCalculator.CurrentWeeklyStreak(activity, today);

        var moduleProgress = modules
            .Select(m =>
            {
                var ms = steps.Where(s => s.ModuleId == m.Id).ToList();
                return new ModuleProgress(m.Id, m.Title, ms.Count(s => StatusOf(s) == ProgressStatus.Completed), ms.Count);
            })
            .ToList();

        var skillProgress = skillList
            .Select(sk =>
            {
                var tagged = steps.Where(s => s.SkillIds.Contains(sk.Id)).ToList();
                return new SkillProgress(sk.Id, sk.Name, tagged.Count(s => StatusOf(s) == ProgressStatus.Completed), tagged.Count);
            })
            .Where(sp => sp.Total > 0)
            .ToList();

        var certifications = steps
            .Where(s => !string.IsNullOrEmpty(s.Certification))
            .Select(s => new CertificationProgress(s.Certification!, s.Title, StatusOf(s)))
            .ToList();

        var recent = steps
            .Select(s => (Step: s, Progress: all.GetValueOrDefault(s.Id)))
            .Where(x => x.Progress is { Status: ProgressStatus.Completed, CompletedAt: not null })
            .OrderByDescending(x => x.Progress!.CompletedAt)
            .Take(5)
            .Select(x => new RecentAchievement(x.Step.Title, x.Progress!.CompletedAt!.Value, XpCalculator.XpFor(x.Step, x.Progress)))
            .ToList();

        return new DashboardModel(
            level, totalXp, streak,
            moduleProgress.Count(m => m.IsComplete), modules.Count,
            moduleProgress, skillProgress, certifications, recent,
            Recommend(modules, steps, StatusOf),
            await agenda.GetWeeklyGoalAsync(ct),
            await agenda.GetNextSessionAsync(ct));
    }

    /// <summary>Prefers work in progress, otherwise the first open step of the earliest module.</summary>
    internal static RecommendedStep? Recommend(IReadOnlyList<Module> modules, IReadOnlyList<ModuleStep> steps, Func<ModuleStep, ProgressStatus> statusOf)
    {
        var order = modules.ToDictionary(m => m.Id, m => m.Order);
        var titles = modules.ToDictionary(m => m.Id, m => m.Title);
        var open = steps
            .Where(s => statusOf(s) != ProgressStatus.Completed)
            .OrderBy(s => order.GetValueOrDefault(s.ModuleId, int.MaxValue))
            .ThenBy(s => s.Order)
            .ToList();

        var inProgress = open.FirstOrDefault(s => statusOf(s) == ProgressStatus.InProgress);
        if (inProgress is not null)
            return new RecommendedStep(inProgress, titles.GetValueOrDefault(inProgress.ModuleId, ""), "Je bent hier al mee bezig. Rond het af.");

        var next = open.FirstOrDefault();
        return next is null ? null : new RecommendedStep(next, titles.GetValueOrDefault(next.ModuleId, ""), "Eerstvolgende stap in je traject.");
    }
}
