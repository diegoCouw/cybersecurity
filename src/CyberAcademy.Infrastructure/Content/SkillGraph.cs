using CyberAcademy.Application.Skills;

namespace CyberAcademy.Infrastructure.Content;

public sealed class SkillGraph(IReadOnlyDictionary<string, IReadOnlyList<string>> requires) : ISkillGraph
{
    public IReadOnlyList<string> RequiresOf(string skillId) =>
        requires.TryGetValue(skillId, out var list) ? list : [];
}
