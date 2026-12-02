namespace CyberAcademy.Application.Agenda;

public sealed record AgendaSession(
    string Id, int Week, string Module, string Goal, string Source, string Record,
    DateOnly? Planned, DateOnly? Done, string Note)
{
    public SessionState State => Done is not null ? SessionState.Done : Planned is not null ? SessionState.Planned : SessionState.Open;
    public bool HasSignal => Goal.Contains("🔔", StringComparison.Ordinal);
}

public enum SessionState { Open, Planned, Done }

public interface IAgendaSource
{
    Task<IReadOnlyList<AgendaSession>> LoadAsync(CancellationToken ct = default);
}

public sealed record WeeklyGoal(int Target, int DoneThisWeek, int PlannedThisWeek)
{
    public bool Reached => DoneThisWeek >= Target;
}
