namespace CyberAcademy.Domain;

public sealed class Skill
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

public sealed class Module
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public int Order { get; set; }
    public string Goal { get; set; } = "";
    public List<ModuleStep> Steps { get; set; } = [];
}

public sealed class ModuleStep
{
    public string Id { get; set; } = "";
    public string ModuleId { get; set; } = "";
    public int Order { get; set; }
    public StepKind Kind { get; set; }
    public Platform Platform { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Topic { get; set; } = "";
    public Difficulty Difficulty { get; set; }
    /// <summary>Own estimate in minutes, not an official figure.</summary>
    public int EstimatedMinutes { get; set; }
    public string? Url { get; set; }
    /// <summary>Related official certification code (e.g. SC-900), if any. Informational only.</summary>
    public string? Certification { get; set; }
    public SyncMode SyncMode { get; set; } = SyncMode.Manual;
    public int Xp { get; set; }
    public List<string> SkillIds { get; set; } = [];
}

public sealed class UserProgress
{
    public string StepId { get; set; } = "";
    public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public ProgressSource Source { get; set; } = ProgressSource.Manual;
    /// <summary>Score in percent (0-100) for validated work such as quizzes.</summary>
    public int? Score { get; set; }
    public int HintsUsed { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Self-assessment of a skill: 0 = nothing yet, 1 = basics, 2 = reasonable, 3 = strong. Used to tune recommendations.</summary>
public sealed class SkillAssessment
{
    public string SkillId { get; set; } = "";
    public int Level { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
