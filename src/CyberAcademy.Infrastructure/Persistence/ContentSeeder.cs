using CyberAcademy.Infrastructure.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CyberAcademy.Infrastructure.Persistence;

/// <summary>Synchronises the catalogue from content files to the database. User progress is never touched.</summary>
public sealed class ContentSeeder(AcademyDbContext db, ILogger<ContentSeeder> logger)
{
    public async Task SeedAsync(ContentSet content, CancellationToken ct = default)
    {
        var existingSkills = await db.Skills.ToDictionaryAsync(s => s.Id, ct);
        foreach (var s in content.Skills)
        {
            if (existingSkills.TryGetValue(s.Id, out var e)) e.Name = s.Name;
            else db.Skills.Add(new Domain.Skill { Id = s.Id, Name = s.Name });
        }

        var existingModules = await db.Modules.ToDictionaryAsync(m => m.Id, ct);
        var existingSteps = await db.Steps.ToDictionaryAsync(s => s.Id, ct);

        foreach (var m in content.Modules)
        {
            if (existingModules.TryGetValue(m.Id, out var em))
            {
                em.Title = m.Title;
                em.Order = m.Order;
                em.Goal = m.Goal;
            }
            else
            {
                db.Modules.Add(new Domain.Module { Id = m.Id, Title = m.Title, Order = m.Order, Goal = m.Goal });
            }

            foreach (var s in m.Steps)
            {
                if (existingSteps.TryGetValue(s.Id, out var es))
                {
                    es.ModuleId = s.ModuleId; es.Order = s.Order; es.Kind = s.Kind; es.Platform = s.Platform;
                    es.Title = s.Title; es.Description = s.Description; es.Topic = s.Topic; es.Difficulty = s.Difficulty;
                    es.EstimatedMinutes = s.EstimatedMinutes; es.Url = s.Url; es.Certification = s.Certification;
                    es.SyncMode = s.SyncMode; es.Xp = s.Xp; es.SkillIds = [.. s.SkillIds];
                }
                else
                {
                    db.Steps.Add(new Domain.ModuleStep
                    {
                        Id = s.Id, ModuleId = s.ModuleId, Order = s.Order, Kind = s.Kind, Platform = s.Platform,
                        Title = s.Title, Description = s.Description, Topic = s.Topic, Difficulty = s.Difficulty,
                        EstimatedMinutes = s.EstimatedMinutes, Url = s.Url, Certification = s.Certification,
                        SyncMode = s.SyncMode, Xp = s.Xp, SkillIds = [.. s.SkillIds],
                    });
                }
            }
        }

        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
        logger.LogInformation("Catalogue synchronised: {Modules} modules, {Skills} skills", content.Modules.Count, content.Skills.Count);
    }
}
