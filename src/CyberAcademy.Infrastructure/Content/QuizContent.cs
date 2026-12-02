using CyberAcademy.Application.Quiz;
using CyberAcademy.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CyberAcademy.Infrastructure.Content;

public sealed class QuizCatalog(IReadOnlyList<QuizDefinition> quizzes) : IQuizCatalog
{
    private readonly Dictionary<string, QuizDefinition> _byStep = quizzes.ToDictionary(q => q.StepId);

    public QuizDefinition? Find(string stepId) => _byStep.GetValueOrDefault(stepId);

    public IReadOnlyCollection<QuizDefinition> All => _byStep.Values;

    public static QuizCatalog LoadEmbedded(ContentSet content)
    {
        var assembly = typeof(AssemblyMarker).Assembly;
        var texts = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".quizzes.yaml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.Ordinal)
            .Select(n =>
            {
                using var stream = assembly.GetManifestResourceStream(n)!;
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd();
            });
        return Parse(texts, content);
    }

    public static QuizCatalog Parse(IEnumerable<string> yamlDocuments, ContentSet content)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var steps = content.Modules.SelectMany(m => m.Steps).ToDictionary(s => s.Id);
        var skillIds = content.Skills.Select(s => s.Id).ToHashSet();
        var errors = new List<string>();
        var quizzes = new List<QuizDefinition>();
        var seenQuestionIds = new HashSet<string>();

        foreach (var text in yamlDocuments)
        {
            var file = deserializer.Deserialize<QuizFile>(text) ?? new QuizFile();
            foreach (var q in file.Quizzes ?? [])
            {
                var stepId = q.StepId ?? "";
                if (!steps.TryGetValue(stepId, out var step)) errors.Add($"Quiz references unknown step '{stepId}'.");
                else if (step.Kind != StepKind.Quiz) errors.Add($"Step '{stepId}' is not of kind Quiz.");
                if (quizzes.Any(x => x.StepId == stepId)) errors.Add($"Duplicate quiz for step '{stepId}'.");
                if (q.PassPercent is < 1 or > 100) errors.Add($"Quiz '{stepId}' has an invalid passPercent.");

                var questions = new List<QuizQuestion>();
                foreach (var item in q.Questions ?? [])
                {
                    var id = item.Id ?? "";
                    var options = item.Options ?? [];
                    if (string.IsNullOrWhiteSpace(id) || !seenQuestionIds.Add(id)) errors.Add($"Question id '{id}' is empty or duplicate.");
                    if (string.IsNullOrWhiteSpace(item.Prompt)) errors.Add($"Question '{id}' has no prompt.");
                    if (options.Count < 2) errors.Add($"Question '{id}' needs at least two options.");
                    if (item.Correct < 0 || item.Correct >= options.Count) errors.Add($"Question '{id}' has a correct index outside the options.");
                    if (options.Distinct().Count() != options.Count) errors.Add($"Question '{id}' has duplicate options.");
                    if (string.IsNullOrWhiteSpace(item.Explanation)) errors.Add($"Question '{id}' has no explanation.");
                    foreach (var sk in item.Skills ?? [])
                        if (!skillIds.Contains(sk)) errors.Add($"Question '{id}' references unknown skill '{sk}'.");

                    questions.Add(new QuizQuestion(id, item.Prompt ?? "", options, item.Correct, item.Explanation ?? "", item.Skills ?? []));
                }
                if (questions.Count == 0) errors.Add($"Quiz '{stepId}' has no questions.");
                quizzes.Add(new QuizDefinition(stepId, q.PassPercent, questions));
            }
        }

        if (errors.Count > 0) throw new ContentValidationException(errors);
        return new QuizCatalog(quizzes);
    }

    private sealed class QuizFile { public List<QuizDto>? Quizzes { get; set; } }

    private sealed class QuizDto
    {
        public string? StepId { get; set; }
        public int PassPercent { get; set; } = 70;
        public List<QuestionDto>? Questions { get; set; }
    }

    private sealed class QuestionDto
    {
        public string? Id { get; set; }
        public string? Prompt { get; set; }
        public List<string>? Options { get; set; }
        public int Correct { get; set; } = -1;
        public string? Explanation { get; set; }
        public List<string>? Skills { get; set; }
    }
}
