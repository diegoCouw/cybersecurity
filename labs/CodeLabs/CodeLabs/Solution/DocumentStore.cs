namespace CodeLabs;

/// <summary>Referentieoplossing oefening 3: eerst het volledige pad bepalen, dan controleren dat het binnen de root valt.</summary>
public sealed class DocumentStore(string rootDirectory)
{
    public string Read(string fileName)
    {
        var root = Path.GetFullPath(rootDirectory);
        var full = Path.GetFullPath(Path.Combine(root, fileName));

        // Met een slot-scheidingsteken vergelijken: "/data/docs" mag niet "/data/docs-private" doorlaten.
        var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!full.StartsWith(prefix, comparison))
            throw new ArgumentException("Bestand valt buiten de toegestane map.", nameof(fileName));

        return File.ReadAllText(full);
    }
}
