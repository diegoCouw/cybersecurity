using CyberAcademy.Application.Skills;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Dashboard;

/// <summary>
/// Rule-based recommendations (no AI). Order of the rules:
/// 1. Finish what is in progress.
/// 2. Otherwise stay in the earliest module that still has open steps, so the path stays coherent.
/// 3. Within that module prefer steps whose skills have their prerequisites in order, and skills the learner rated low.
/// 4. Otherwise the first open step.
/// </summary>
public static class RecommendationEngine
{
    public static RecommendedStep? Recommend(
        IReadOnlyList<Module> modules,
        IReadOnlyList<ModuleStep> steps,
        Func<ModuleStep, ProgressStatus> statusOf,
        IReadOnlyDictionary<string, SkillNode>? nodes = null)
    {
        nodes ??= new Dictionary<string, SkillNode>();
        var order = modules.ToDictionary(m => m.Id, m => m.Order);
        var titles = modules.ToDictionary(m => m.Id, m => m.Title);
        string ModuleTitle(ModuleStep s) => titles.GetValueOrDefault(s.ModuleId, "");

        var open = steps
            .Where(s => statusOf(s) != ProgressStatus.Completed)
            .OrderBy(s => order.GetValueOrDefault(s.ModuleId, int.MaxValue))
            .ThenBy(s => s.Order)
            .ToList();
        if (open.Count == 0) return null;

        var inProgress = open.FirstOrDefault(s => statusOf(s) == ProgressStatus.InProgress);
        if (inProgress is not null)
            return new RecommendedStep(inProgress, ModuleTitle(inProgress), "Je bent hier al mee bezig. Rond het af.");

        var firstModule = open[0].ModuleId;
        var candidates = open.Where(s => s.ModuleId == firstModule).ToList();

        var ranked = candidates
            .Select((s, index) => (Step: s, Index: index, Info: Assess(s, nodes)))
            .OrderBy(x => x.Info.Blocked)
            .ThenByDescending(x => x.Info.Need)
            .ThenBy(x => x.Index)
            .ToList();

        var best = ranked[0];
        if (best.Info.Blocked)
        {
            var names = string.Join(", ", best.Info.MissingNames);
            return new RecommendedStep(best.Step, ModuleTitle(best.Step),
                $"Let op: de voorkennis ({names}) is nog niet op orde. Overweeg die stof eerst, of vink aan wat je al beheerst.");
        }
        if (best.Info.Need >= 2 && best.Info.NeedSkillName is not null)
            return new RecommendedStep(best.Step, ModuleTitle(best.Step),
                $"Je schatte je kennis van {best.Info.NeedSkillName} laag in ({SelfLevels.Label(3 - best.Info.Need)}). Deze stap helpt daarbij.");
        return new RecommendedStep(best.Step, ModuleTitle(best.Step), "Eerstvolgende stap in je traject.");
    }

    private static (bool Blocked, IReadOnlyList<string> MissingNames, int Need, string? NeedSkillName) Assess(
        ModuleStep step, IReadOnlyDictionary<string, SkillNode> nodes)
    {
        var related = step.SkillIds.Where(nodes.ContainsKey).Select(id => nodes[id]).ToList();
        if (related.Count == 0) return (false, [], 0, null);

        var missing = related.SelectMany(n => n.MissingPrerequisites).Select(r => r.Name).Distinct().ToList();
        // Only treat a step as blocked when every skill it trains is locked: one open skill is enough to make progress.
        var blocked = related.All(n => n.Status == SkillStatus.Locked);
        var weakest = related.OrderBy(n => n.SelfLevel).First();
        return (blocked, missing, SelfLevels.Max - weakest.SelfLevel, weakest.Name);
    }
}
