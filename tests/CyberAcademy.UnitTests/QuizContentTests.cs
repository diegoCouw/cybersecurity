using CyberAcademy.Domain;
using CyberAcademy.Infrastructure.Content;
using Xunit;

namespace CyberAcademy.UnitTests;

public class QuizContentTests
{
    [Fact]
    public void EmbeddedQuizzes_AreValid_AndCoverEveryQuizStep()
    {
        var content = ContentLoader.LoadEmbedded();
        var catalog = QuizCatalog.LoadEmbedded(content);

        var quizSteps = content.Modules.SelectMany(m => m.Steps).Where(s => s.Kind == StepKind.Quiz).Select(s => s.Id).ToList();
        Assert.NotEmpty(quizSteps);
        foreach (var id in quizSteps)
            Assert.NotNull(catalog.Find(id));
        Assert.Equal(quizSteps.Count, catalog.All.Count);
    }

    [Fact]
    public void EmbeddedQuizzes_HaveSensibleQuestions()
    {
        var catalog = QuizCatalog.LoadEmbedded(ContentLoader.LoadEmbedded());
        foreach (var quiz in catalog.All)
        {
            Assert.True(quiz.Questions.Count >= 5, $"{quiz.StepId} has too few questions");
            Assert.All(quiz.Questions, q =>
            {
                Assert.InRange(q.CorrectIndex, 0, q.Options.Count - 1);
                Assert.False(string.IsNullOrWhiteSpace(q.Explanation));
            });
        }
    }

    [Fact]
    public void CorrectAnswers_AreNotAlwaysInTheSamePosition()
    {
        var positions = QuizCatalog.LoadEmbedded(ContentLoader.LoadEmbedded()).All
            .SelectMany(q => q.Questions).Select(q => q.CorrectIndex).Distinct().ToList();
        Assert.True(positions.Count >= 3);
    }

    private static ContentSet Content() => ContentLoader.Parse(["""
        skills:
          - { id: s1, name: S }
        modules:
          - id: m1
            title: M
            steps:
              - { id: quiz1, kind: Quiz, platform: Academy, title: Quiz }
              - { id: ext1, kind: External, platform: TryHackMe, title: Ext, url: "https://example.org" }
        """]);

    [Theory]
    [InlineData("correct: 5")]
    [InlineData("correct: -1")]
    public void Parse_CorrectIndexOutsideOptions_IsRejected(string correct)
    {
        var yaml = $$"""
            quizzes:
              - stepId: quiz1
                questions:
                  - { id: x1, prompt: P, options: [a, b], {{correct}}, explanation: E }
            """;
        var ex = Assert.Throws<ContentValidationException>(() => QuizCatalog.Parse([yaml], Content()));
        Assert.Contains(ex.Errors, e => e.Contains("correct index"));
    }

    [Fact]
    public void Parse_QuizForNonQuizStep_IsRejected()
    {
        var yaml = """
            quizzes:
              - stepId: ext1
                questions:
                  - { id: x1, prompt: P, options: [a, b], correct: 0, explanation: E }
            """;
        var ex = Assert.Throws<ContentValidationException>(() => QuizCatalog.Parse([yaml], Content()));
        Assert.Contains(ex.Errors, e => e.Contains("not of kind Quiz"));
    }

    [Fact]
    public void Parse_UnknownStepAndDuplicateOptions_AreRejected()
    {
        var yaml = """
            quizzes:
              - stepId: ghost
                questions:
                  - { id: x1, prompt: P, options: [a, a], correct: 0, explanation: E }
            """;
        var ex = Assert.Throws<ContentValidationException>(() => QuizCatalog.Parse([yaml], Content()));
        Assert.Contains(ex.Errors, e => e.Contains("unknown step 'ghost'"));
        Assert.Contains(ex.Errors, e => e.Contains("duplicate options"));
    }
}
