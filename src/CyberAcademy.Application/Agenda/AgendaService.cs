using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Gamification;

namespace CyberAcademy.Application.Agenda;

public sealed class AgendaService(IAgendaSource source, IClock clock)
{
    /// <summary>Two sessions of about 2.5 hours match 5 study hours a week.</summary>
    public const int WeeklySessionTarget = 2;

    public Task<IReadOnlyList<AgendaSession>> GetSessionsAsync(CancellationToken ct = default) => source.LoadAsync(ct);

    public async Task<WeeklyGoal> GetWeeklyGoalAsync(CancellationToken ct = default)
    {
        var sessions = await source.LoadAsync(ct);
        var weekStart = StreakCalculator.WeekStart(DateOnly.FromDateTime(clock.UtcNow.UtcDateTime));
        var weekEnd = weekStart.AddDays(6);
        bool InWeek(DateOnly? d) => d is { } date && date >= weekStart && date <= weekEnd;
        return new WeeklyGoal(WeeklySessionTarget, sessions.Count(s => InWeek(s.Done)), sessions.Count(s => InWeek(s.Planned) && s.Done is null));
    }

    public async Task<AgendaSession?> GetNextSessionAsync(CancellationToken ct = default) =>
        (await source.LoadAsync(ct)).FirstOrDefault(s => s.State != SessionState.Done);
}
