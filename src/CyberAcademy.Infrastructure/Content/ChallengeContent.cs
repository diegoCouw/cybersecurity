using System.Text.RegularExpressions;
using CyberAcademy.Application.Challenges;
using CyberAcademy.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CyberAcademy.Infrastructure.Content;

public sealed partial class ChallengeCatalog(IReadOnlyList<ChallengeDefinition> challenges) : IChallengeCatalog
{
    private readonly Dictionary<string, ChallengeDefinition> _byStep = challenges.ToDictionary(c => c.StepId);

    public ChallengeDefinition? Find(string stepId) => _byStep.GetValueOrDefault(stepId);

    public IReadOnlyCollection<ChallengeDefinition> All => _byStep.Values;

    public static ChallengeCatalog LoadEmbedded(ContentSet content)
    {
        var assembly = typeof(AssemblyMarker).Assembly;
        var texts = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".challenges.yaml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.Ordinal)
            .Select(n =>
            {
                using var stream = assembly.GetManifestResourceStream(n)!;
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd();
            });
        return Parse(texts, content);
    }

    public static ChallengeCatalog Parse(IEnumerable<string> yamlDocuments, ContentSet content)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var steps = content.Modules.SelectMany(m => m.Steps).ToDictionary(s => s.Id);
        var errors = new List<string>();
        var result = new List<ChallengeDefinition>();

        foreach (var text in yamlDocuments)
        {
            var file = deserializer.Deserialize<ChallengeFile>(text) ?? new ChallengeFile();
            foreach (var c in file.Challenges ?? [])
            {
                var stepId = c.StepId ?? "";
                if (!steps.TryGetValue(stepId, out var step)) errors.Add($"Challenge references unknown step '{stepId}'.");
                else if (step.Kind is not (StepKind.Lab or StepKind.Challenge)) errors.Add($"Step '{stepId}' is not of kind Lab or Challenge.");
                if (result.Any(x => x.StepId == stepId)) errors.Add($"Duplicate challenge for step '{stepId}'.");
                if (string.IsNullOrWhiteSpace(c.Scenario)) errors.Add($"Challenge '{stepId}' has no scenario.");
                if (string.IsNullOrWhiteSpace(c.Objective)) errors.Add($"Challenge '{stepId}' has no objective.");
                if (c.FlagSha256 is null || !Sha256Hex().IsMatch(c.FlagSha256)) errors.Add($"Challenge '{stepId}' needs flagSha256 as 64 lowercase hex characters.");
                var hints = c.Hints ?? [];
                if (hints.Count < 2) errors.Add($"Challenge '{stepId}' needs at least two hints.");
                if (hints.Any(string.IsNullOrWhiteSpace)) errors.Add($"Challenge '{stepId}' has an empty hint.");
                if (c.LabUrl is null && string.IsNullOrWhiteSpace(c.Instructions))
                    errors.Add($"Challenge '{stepId}' needs a labUrl or instructions.");
                if (c.LabUrl is not null && !IsLocalLabUrl(c.LabUrl))
                    errors.Add($"Challenge '{stepId}' labUrl must be http(s) on localhost or 127.0.0.1 only.");

                result.Add(new ChallengeDefinition(stepId, c.Scenario ?? "", c.Objective ?? "", c.LabUrl, c.FlagSha256 ?? "", hints, string.IsNullOrWhiteSpace(c.Instructions) ? null : c.Instructions.Trim()));
            }
        }

        if (errors.Count > 0) throw new ContentValidationException(errors);
        return new ChallengeCatalog(result);
    }

    /// <summary>Labs are deliberately vulnerable, so the catalogue may only point to the learner's own machine.</summary>
    public static bool IsLocalLabUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme is "http" or "https"
        && (uri.Host == "localhost" || uri.Host == "127.0.0.1");

    [GeneratedRegex("^[0-9a-f]{64}$")]
    private static partial Regex Sha256Hex();

    private sealed class ChallengeFile { public List<ChallengeDto>? Challenges { get; set; } }

    private sealed class ChallengeDto
    {
        public string? StepId { get; set; }
        public string? Scenario { get; set; }
        public string? Objective { get; set; }
        public string? LabUrl { get; set; }
        public string? Instructions { get; set; }
        public string? FlagSha256 { get; set; }
        public List<string>? Hints { get; set; }
    }
}
