using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Dashboard;
using CyberAcademy.Domain;
using Microsoft.EntityFrameworkCore;

namespace CyberAcademy.Infrastructure.Persistence;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

public sealed class EfCatalogRepository(AcademyDbContext db) : ICatalogRepository
{
    public async Task<IReadOnlyList<Module>> GetModulesAsync(CancellationToken ct = default) =>
        await db.Modules.AsNoTracking().OrderBy(m => m.Order).ToListAsync(ct);

    public async Task<IReadOnlyList<ModuleStep>> GetStepsAsync(CancellationToken ct = default) =>
        await db.Steps.AsNoTracking().OrderBy(s => s.ModuleId).ThenBy(s => s.Order).ToListAsync(ct);

    public Task<ModuleStep?> GetStepAsync(string stepId, CancellationToken ct = default) =>
        db.Steps.AsNoTracking().FirstOrDefaultAsync(s => s.Id == stepId, ct);
}

public sealed class EfProgressRepository(AcademyDbContext db) : IProgressRepository
{
    public async Task<IReadOnlyDictionary<string, UserProgress>> GetAllAsync(CancellationToken ct = default) =>
        await db.Progress.AsNoTracking().ToDictionaryAsync(p => p.StepId, ct);

    public Task<UserProgress?> GetAsync(string stepId, CancellationToken ct = default) =>
        db.Progress.AsNoTracking().FirstOrDefaultAsync(p => p.StepId == stepId, ct);

    public async Task SaveAsync(UserProgress progress, CancellationToken ct = default)
    {
        var exists = await db.Progress.AnyAsync(p => p.StepId == progress.StepId, ct);
        if (exists)
            db.Progress.Update(progress);
        else
            db.Progress.Add(progress);
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }
}

public sealed class EfSkillCatalog(AcademyDbContext db) : ISkillCatalog
{
    public async Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken ct = default) =>
        await db.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
}

public sealed class EfAssessmentRepository(AcademyDbContext db) : CyberAcademy.Application.Skills.IAssessmentRepository
{
    public async Task<IReadOnlyDictionary<string, SkillAssessment>> GetAllAsync(CancellationToken ct = default) =>
        await db.SkillAssessments.AsNoTracking().ToDictionaryAsync(a => a.SkillId, ct);

    public async Task SaveAsync(SkillAssessment assessment, CancellationToken ct = default)
    {
        var exists = await db.SkillAssessments.AnyAsync(a => a.SkillId == assessment.SkillId, ct);
        if (exists)
            db.SkillAssessments.Update(assessment);
        else
            db.SkillAssessments.Add(assessment);
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }
}
