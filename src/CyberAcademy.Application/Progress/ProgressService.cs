using CyberAcademy.Application.Abstractions;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Progress;

public sealed class StepNotFoundException(string stepId) : Exception($"Step '{stepId}' does not exist.");

public sealed class ProgressService(ICatalogRepository catalog, IProgressRepository progress, IClock clock)
{
    private const int MaxNotesLength = 2000;

    /// <summary>
    /// Registers manual progress for a step. Manual registration never counts as validated work.
    /// </summary>
    public async Task<UserProgress> SetManualStatusAsync(string stepId, ProgressStatus status, string? notes = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(stepId))
            throw new ArgumentException("Step id is required.", nameof(stepId));
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (notes is { Length: > MaxNotesLength })
            throw new ArgumentException($"Notes may be at most {MaxNotesLength} characters.", nameof(notes));

        var step = await catalog.GetStepAsync(stepId, ct) ?? throw new StepNotFoundException(stepId);
        var now = clock.UtcNow;
        var current = await progress.GetAsync(step.Id, ct) ?? new UserProgress { StepId = step.Id };

        switch (status)
        {
            case ProgressStatus.NotStarted:
                current.StartedAt = null;
                current.CompletedAt = null;
                break;
            case ProgressStatus.InProgress:
                current.StartedAt ??= now;
                current.CompletedAt = null;
                break;
            case ProgressStatus.Completed:
                current.StartedAt ??= now;
                current.CompletedAt = now;
                break;
        }

        current.Status = status;
        current.Source = ProgressSource.Manual;
        if (notes is not null)
            current.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        await progress.SaveAsync(current, ct);
        return current;
    }
}
