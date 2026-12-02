using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Dashboard;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Skills;

public sealed class SkillNotFoundException(string skillId) : Exception($"Unknown skill '{skillId}'.");

public sealed class SkillTreeService(
    ICatalogRepository catalog,
    IProgressRepository progress,
    ISkillCatalog skills,
    ISkillGraph graph,
    IAssessmentRepository assessments,
    IClock clock)
{
    /// <summary>Mastery at which a skill counts as mastered.</summary>
    public const double MasteredAt = 0.8;

    /// <summary>Mastery a prerequisite needs before the skills that build on it count as unlocked. Advisory only: nothing is ever blocked.</summary>
    public const double PrerequisiteMet = 0.5;

    public async Task<SkillTreeModel> GetAsync(CancellationToken ct = default)
    {
        var skillList = await skills.GetSkillsAsync(ct);
        var steps = await catalog.GetStepsAsync(ct);
        var all = await progress.GetAllAsync(ct);
        var self = await assessments.GetAllAsync(ct);

        var names = skillList.ToDictionary(s => s.Id, s => s.Name);
        var mastery = skillList.ToDictionary(s => s.Id, s => Mastery(s.Id, steps, all));
        var stepCounts = skillList.ToDictionary(s => s.Id, s => steps.Count(st => st.SkillIds.Contains(s.Id)));

        var tiers = new Dictionary<string, int>();
        int TierOf(string id, HashSet<string> visiting)
        {
            if (tiers.TryGetValue(id, out var t)) return t;
            if (!visiting.Add(id)) return 0; // cycle guard; the content loader rejects cycles
            var requires = graph.RequiresOf(id).Where(names.ContainsKey).ToList();
            var tier = requires.Count == 0 ? 0 : 1 + requires.Max(r => TierOf(r, visiting));
            visiting.Remove(id);
            return tiers[id] = tier;
        }

        var nodes = new List<SkillNode>();
        foreach (var skill in skillList)
        {
            var requires = graph.RequiresOf(skill.Id).Where(names.ContainsKey).ToList();
            var missing = requires.Where(r => mastery[r] < PrerequisiteMet).Select(r => new SkillRef(r, names[r])).ToList();
            var m = mastery[skill.Id];
            var status =
                m >= MasteredAt ? SkillStatus.Mastered :
                m > 0 ? SkillStatus.InProgress :
                missing.Count > 0 ? SkillStatus.Locked :
                SkillStatus.Available;

            nodes.Add(new SkillNode(
                skill.Id, skill.Name, TierOf(skill.Id, []),
                requires.Select(r => new SkillRef(r, names[r])).ToList(), missing,
                stepCounts[skill.Id], m, self.TryGetValue(skill.Id, out var a) ? a.Level : 0, status));
        }

        return new SkillTreeModel(nodes.OrderBy(n => n.Tier).ThenBy(n => n.Name, StringComparer.CurrentCulture).ToList());
    }

    public async Task SetSelfAssessmentAsync(string skillId, int level, CancellationToken ct = default)
    {
        if (level is < SelfLevels.Min or > SelfLevels.Max)
            throw new ArgumentOutOfRangeException(nameof(level), $"Level must be between {SelfLevels.Min} and {SelfLevels.Max}.");
        var skillList = await skills.GetSkillsAsync(ct);
        if (skillList.All(s => s.Id != skillId))
            throw new SkillNotFoundException(skillId);

        await assessments.SaveAsync(new SkillAssessment { SkillId = skillId, Level = level, UpdatedAt = clock.UtcNow }, ct);
    }

    /// <summary>Share of the XP weight of all steps tagged with this skill that is completed (0 to 1). Steps without XP weigh 1.</summary>
    public static double Mastery(string skillId, IReadOnlyList<ModuleStep> steps, IReadOnlyDictionary<string, UserProgress> all)
    {
        var tagged = steps.Where(s => s.SkillIds.Contains(skillId)).ToList();
        if (tagged.Count == 0) return 0;
        double Weight(ModuleStep s) => Math.Max(1, s.Xp);
        var total = tagged.Sum(Weight);
        var done = tagged.Where(s => all.TryGetValue(s.Id, out var p) && p.Status == ProgressStatus.Completed).Sum(Weight);
        return done / total;
    }
}
