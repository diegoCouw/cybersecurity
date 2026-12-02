using CyberAcademy.Domain;

namespace CyberAcademy.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

public interface ICatalogRepository
{
    Task<IReadOnlyList<Module>> GetModulesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ModuleStep>> GetStepsAsync(CancellationToken ct = default);
    Task<ModuleStep?> GetStepAsync(string stepId, CancellationToken ct = default);
}

public interface IProgressRepository
{
    Task<IReadOnlyDictionary<string, UserProgress>> GetAllAsync(CancellationToken ct = default);
    Task<UserProgress?> GetAsync(string stepId, CancellationToken ct = default);
    Task SaveAsync(UserProgress progress, CancellationToken ct = default);
}
