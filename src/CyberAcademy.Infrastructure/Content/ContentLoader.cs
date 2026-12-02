using CyberAcademy.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CyberAcademy.Infrastructure.Content;

public sealed record ContentSet(
    IReadOnlyList<Skill> Skills,
    IReadOnlyList<Module> Modules,
    IReadOnlyDictionary<string, IReadOnlyList<string>>? SkillRequires = null)
{
    /// <summary>Prerequisites per skill id, from the YAML. Kept out of the database on purpose: the skill graph is content, not user data.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Requires { get; } = SkillRequires ?? new Dictionary<string, IReadOnlyList<string>>();
}

public sealed class ContentValidationException(IReadOnlyList<string> errors)
    : Exception("Content is invalid:" + Environment.NewLine + string.Join(Environment.NewLine, errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>Loads the catalogue (modules, steps, skills) from YAML and validates it.</summary>
public static class ContentLoader
{
    public static ContentSet LoadEmbedded()
    {
        var assembly = typeof(AssemblyMarker).Assembly;
        var names = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase)
                && !n.EndsWith(".quizzes.yaml", StringComparison.OrdinalIgnoreCase)
                && !n.EndsWith(".challenges.yaml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        var texts = new List<string>();
        foreach (var name in names)
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            texts.Add(reader.ReadToEnd());
        }
        return Parse(texts);
    }

    public static ContentSet Parse(IEnumerable<string> yamlDocuments)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var skills = new List<Skill>();
        var requires = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var modules = new List<Module>();
        var errors = new List<string>();

        foreach (var text in yamlDocuments)
        {
            var file = deserializer.Deserialize<ContentFileDto>(text) ?? new ContentFileDto();
            foreach (var s in file.Skills ?? [])
            {
                skills.Add(new Skill { Id = s.Id ?? "", Name = s.Name ?? "" });
                if (!string.IsNullOrWhiteSpace(s.Id) && s.Requires is { Count: > 0 })
                    requires[s.Id] = s.Requires;
            }

            foreach (var m in file.Modules ?? [])
            {
                var module = new Module { Id = m.Id ?? "", Title = m.Title ?? "", Order = m.Order, Goal = m.Goal ?? "" };
                var order = 0;
                foreach (var s in m.Steps ?? [])
                {
                    order++;
                    var step = new ModuleStep
                    {
                        Id = s.Id ?? "",
                        ModuleId = module.Id,
                        Order = order,
                        Title = s.Title ?? "",
                        Description = s.Description ?? "",
                        Topic = s.Topic ?? "",
                        EstimatedMinutes = s.Minutes,
                        Url = s.Url,
                        Certification = s.Certification,
                        Xp = s.Xp,
                        SkillIds = s.Skills?.ToList() ?? [],
                    };
                    step.Kind = ParseEnum<StepKind>(s.Kind, StepKind.External, $"step '{step.Id}' kind", errors);
                    step.Platform = ParseEnum<Platform>(s.Platform, Platform.Academy, $"step '{step.Id}' platform", errors);
                    step.Difficulty = ParseEnum<Difficulty>(s.Difficulty, Difficulty.Beginner, $"step '{step.Id}' difficulty", errors);
                    step.SyncMode = ParseEnum<SyncMode>(s.SyncMode, SyncMode.Manual, $"step '{step.Id}' syncMode", errors);
                    module.Steps.Add(step);
                }
                modules.Add(module);
            }
        }

        Validate(skills, modules, errors);
        ValidateSkillGraph(skills, requires, errors);
        if (errors.Count > 0)
            throw new ContentValidationException(errors);
        return new ContentSet(skills, modules, requires);
    }

    private static void Validate(List<Skill> skills, List<Module> modules, List<string> errors)
    {
        var skillIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var s in skills)
        {
            if (string.IsNullOrWhiteSpace(s.Id)) errors.Add("A skill has no id.");
            else if (!skillIds.Add(s.Id)) errors.Add($"Duplicate skill id '{s.Id}'.");
            if (string.IsNullOrWhiteSpace(s.Name)) errors.Add($"Skill '{s.Id}' has no name.");
        }

        var moduleIds = new HashSet<string>(StringComparer.Ordinal);
        var stepIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in modules)
        {
            if (string.IsNullOrWhiteSpace(m.Id)) errors.Add("A module has no id.");
            else if (!moduleIds.Add(m.Id)) errors.Add($"Duplicate module id '{m.Id}'.");
            if (string.IsNullOrWhiteSpace(m.Title)) errors.Add($"Module '{m.Id}' has no title.");

            foreach (var s in m.Steps)
            {
                if (string.IsNullOrWhiteSpace(s.Id)) errors.Add($"A step in module '{m.Id}' has no id.");
                else if (!stepIds.Add(s.Id)) errors.Add($"Duplicate step id '{s.Id}'.");
                if (string.IsNullOrWhiteSpace(s.Title)) errors.Add($"Step '{s.Id}' has no title.");
                if (s.Xp < 0) errors.Add($"Step '{s.Id}' has negative xp.");
                if (s.EstimatedMinutes < 0) errors.Add($"Step '{s.Id}' has negative minutes.");

                foreach (var skill in s.SkillIds)
                    if (!skillIds.Contains(skill)) errors.Add($"Step '{s.Id}' references unknown skill '{skill}'.");

                if (s.Kind == StepKind.External)
                {
                    if (string.IsNullOrWhiteSpace(s.Url))
                        errors.Add($"External step '{s.Id}' has no url.");
                    else if (!Uri.TryCreate(s.Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                        errors.Add($"External step '{s.Id}' has an invalid or non-https url '{s.Url}'.");
                    if (s.Platform == Platform.Academy)
                        errors.Add($"External step '{s.Id}' cannot have platform Academy.");
                }
            }
        }
    }

    private static void ValidateSkillGraph(List<Skill> skills, Dictionary<string, IReadOnlyList<string>> requires, List<string> errors)
    {
        var ids = skills.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var (skill, list) in requires)
        {
            if (list.Distinct().Count() != list.Count) errors.Add($"Skill '{skill}' lists a prerequisite twice.");
            foreach (var r in list)
            {
                if (r == skill) errors.Add($"Skill '{skill}' requires itself.");
                else if (!ids.Contains(r)) errors.Add($"Skill '{skill}' requires unknown skill '{r}'.");
            }
        }

        // Cycle detection (depth-first search with colours).
        var state = new Dictionary<string, int>(StringComparer.Ordinal); // 1 = visiting, 2 = done
        bool Visit(string id)
        {
            if (state.TryGetValue(id, out var s)) return s == 1;
            state[id] = 1;
            foreach (var r in requires.GetValueOrDefault(id) ?? [])
                if (r != id && ids.Contains(r) && Visit(r)) return true;
            state[id] = 2;
            return false;
        }
        foreach (var id in ids)
            if (Visit(id)) { errors.Add($"The skill prerequisites contain a cycle involving '{id}'."); break; }
    }

    private static T ParseEnum<T>(string? value, T fallback, string what, List<string> errors) where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value)) return fallback;
        if (Enum.TryParse<T>(value, ignoreCase: true, out var result) && Enum.IsDefined(result)) return result;
        errors.Add($"Invalid value '{value}' for {what}.");
        return fallback;
    }

    private sealed class ContentFileDto
    {
        public List<SkillDto>? Skills { get; set; }
        public List<ModuleDto>? Modules { get; set; }
    }

    private sealed class SkillDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public List<string>? Requires { get; set; }
    }

    private sealed class ModuleDto
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public int Order { get; set; }
        public string? Goal { get; set; }
        public List<StepDto>? Steps { get; set; }
    }

    private sealed class StepDto
    {
        public string? Id { get; set; }
        public string? Kind { get; set; }
        public string? Platform { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Topic { get; set; }
        public string? Difficulty { get; set; }
        public int Minutes { get; set; }
        public string? Url { get; set; }
        public string? Certification { get; set; }
        public string? SyncMode { get; set; }
        public int Xp { get; set; }
        public List<string>? Skills { get; set; }
    }
}
