using CyberAcademy.Domain;

namespace CyberAcademy.Application.Skills;

public enum SkillStatus { Locked, Available, InProgress, Mastered }

public sealed record SkillRef(string Id, string Name);

public sealed record SkillNode(
    string Id,
    string Name,
    int Tier,
    IReadOnlyList<SkillRef> Requires,
    IReadOnlyList<SkillRef> MissingPrerequisites,
    int StepCount,
    double Mastery,
    int SelfLevel,
    SkillStatus Status);

public sealed record SkillTreeModel(IReadOnlyList<SkillNode> Nodes)
{
    public IEnumerable<IGrouping<int, SkillNode>> ByTier => Nodes.GroupBy(n => n.Tier).OrderBy(g => g.Key);
}

public interface ISkillGraph
{
    IReadOnlyList<string> RequiresOf(string skillId);
}

public interface IAssessmentRepository
{
    Task<IReadOnlyDictionary<string, SkillAssessment>> GetAllAsync(CancellationToken ct = default);
    Task SaveAsync(SkillAssessment assessment, CancellationToken ct = default);
}

public static class SelfLevels
{
    public const int Min = 0;
    public const int Max = 3;

    public static string Label(int level) => level switch
    {
        0 => "Nog niets",
        1 => "Basis",
        2 => "Redelijk",
        3 => "Sterk",
        _ => "Onbekend",
    };
}
