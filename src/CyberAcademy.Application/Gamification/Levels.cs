namespace CyberAcademy.Application.Gamification;

public sealed record LevelDefinition(int Level, string Name, int MinXp);

public sealed record LevelInfo(LevelDefinition Current, LevelDefinition? Next, int TotalXp, int XpIntoLevel, int XpNeededForNext)
{
    /// <summary>Fraction (0..1) of the way to the next level; 1 at the top level.</summary>
    public double Progress => Next is null ? 1.0 : XpNeededForNext == 0 ? 1.0 : (double)XpIntoLevel / XpNeededForNext;
}

public static class LevelCatalog
{
    /// <summary>XP thresholds are a first guess and meant to be tuned once more content exists.</summary>
    public static readonly IReadOnlyList<LevelDefinition> Default =
    [
        new(1, "Cyber Beginner", 0),
        new(2, "Security Explorer", 100),
        new(3, "Web Security Analyst", 300),
        new(4, "Application Security Developer", 600),
        new(5, "DevSecOps Engineer", 1000),
        new(6, "Cloud Security Specialist", 1500),
        new(7, "Cybersecurity Expert", 2200),
    ];

    public static LevelInfo For(int totalXp, IReadOnlyList<LevelDefinition>? levels = null)
    {
        levels ??= Default;
        var xp = Math.Max(0, totalXp);
        var current = levels.Last(l => l.MinXp <= xp);
        var next = levels.FirstOrDefault(l => l.MinXp > xp);
        var into = xp - current.MinXp;
        var needed = next is null ? 0 : next.MinXp - current.MinXp;
        return new LevelInfo(current, next, xp, into, needed);
    }
}
