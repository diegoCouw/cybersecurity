using CyberAcademy.Application.Abstractions;
using CyberAcademy.Domain;

namespace CyberAcademy.UnitTests.Fakes;

public sealed class FakeClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = now;
}

public sealed class FakeCatalogRepository(IEnumerable<Module> modules) : ICatalogRepository
{
    private readonly List<Module> _modules = modules.ToList();

    public Task<IReadOnlyList<Module>> GetModulesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Module>>(_modules.OrderBy(m => m.Order).ToList());

    public Task<IReadOnlyList<ModuleStep>> GetStepsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ModuleStep>>(_modules.SelectMany(m => m.Steps).ToList());

    public Task<ModuleStep?> GetStepAsync(string stepId, CancellationToken ct = default) =>
        Task.FromResult(_modules.SelectMany(m => m.Steps).FirstOrDefault(s => s.Id == stepId));
}

public sealed class FakeProgressRepository : IProgressRepository
{
    public Dictionary<string, UserProgress> Store { get; } = [];

    public Task<IReadOnlyDictionary<string, UserProgress>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyDictionary<string, UserProgress>>(new Dictionary<string, UserProgress>(Store));

    public Task<UserProgress?> GetAsync(string stepId, CancellationToken ct = default) =>
        Task.FromResult(Store.GetValueOrDefault(stepId));

    public Task SaveAsync(UserProgress progress, CancellationToken ct = default)
    {
        Store[progress.StepId] = progress;
        return Task.CompletedTask;
    }
}

public static class TestData
{
    public static List<Module> Modules() =>
    [
        new Module
        {
            Id = "m1", Title = "Module 1", Order = 1,
            Steps =
            [
                new ModuleStep { Id = "a", ModuleId = "m1", Order = 1, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = "Alpha room", Topic = "Networking", Url = "https://example.org/a" },
                new ModuleStep { Id = "b", ModuleId = "m1", Order = 2, Kind = StepKind.External, Platform = Platform.PortSwigger, Title = "SQL injection", Topic = "SQLi", Url = "https://example.org/b" },
                new ModuleStep { Id = "q", ModuleId = "m1", Order = 3, Kind = StepKind.Quiz, Platform = Platform.Academy, Title = "Quiz" },
            ],
        },
    ];
}

public sealed class FakeAgendaSource(IEnumerable<CyberAcademy.Application.Agenda.AgendaSession> sessions) : CyberAcademy.Application.Agenda.IAgendaSource
{
    public Task<IReadOnlyList<CyberAcademy.Application.Agenda.AgendaSession>> LoadAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<CyberAcademy.Application.Agenda.AgendaSession>>(sessions.ToList());
}

public sealed class FakeSkillCatalog(IEnumerable<Skill> skills) : CyberAcademy.Application.Dashboard.ISkillCatalog
{
    public Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Skill>>(skills.ToList());
}

public sealed class FakeQuizCatalog(params CyberAcademy.Application.Quiz.QuizDefinition[] quizzes) : CyberAcademy.Application.Quiz.IQuizCatalog
{
    public CyberAcademy.Application.Quiz.QuizDefinition? Find(string stepId) => quizzes.FirstOrDefault(q => q.StepId == stepId);
}
