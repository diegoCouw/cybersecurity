namespace CodeLabs.Tests;

/// <summary>Vlaggen van de code-opdrachten. Lees dit bestand pas nadat je een oefening hebt opgelost.</summary>
public static class Flags
{
    public const string Sqli = "CYBER{code-lab-parameterized-query}";
    public const string Password = "CYBER{code-lab-pbkdf2-salt}";
    public const string PathTraversal = "CYBER{code-lab-path-stays-in-root}";
}

public static class LabSupport
{
    /// <summary>Schrijft de vlag naar labs/CodeLabs/vlaggen/&lt;naam&gt;.txt zodra de beveiligingstests van een oefening slagen.</summary>
    public static string Reward(string exerciseName, string flag)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "CodeLabs.slnx")))
            dir = dir.Parent;
        var target = Path.Combine(dir?.FullName ?? AppContext.BaseDirectory, "vlaggen");
        Directory.CreateDirectory(target);
        var file = Path.Combine(target, exerciseName + ".txt");
        File.WriteAllText(file, flag + Environment.NewLine);
        return file;
    }
}
