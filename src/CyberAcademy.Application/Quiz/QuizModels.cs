namespace CyberAcademy.Application.Quiz;

public sealed record QuizQuestion(string Id, string Prompt, IReadOnlyList<string> Options, int CorrectIndex, string Explanation, IReadOnlyList<string> SkillIds);

public sealed record QuizDefinition(string StepId, int PassPercent, IReadOnlyList<QuizQuestion> Questions);

/// <summary>What the learner sees before answering: never the correct answers or explanations.</summary>
public sealed record QuizQuestionView(string Id, string Prompt, IReadOnlyList<string> Options);

public sealed record QuizView(string StepId, string Title, int PassPercent, IReadOnlyList<QuizQuestionView> Questions);

public sealed record QuizQuestionResult(string Id, string Prompt, IReadOnlyList<string> Options, int? ChosenIndex, int CorrectIndex, bool Correct, string Explanation);

public sealed record QuizResult(int ScorePercent, int BestScorePercent, bool Passed, int Correct, int Total, IReadOnlyList<QuizQuestionResult> Questions);

public interface IQuizCatalog
{
    QuizDefinition? Find(string stepId);
}
