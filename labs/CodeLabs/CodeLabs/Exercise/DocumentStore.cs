namespace CodeLabs;

/// <summary>
/// OEFENING 3: path traversal herstellen.
/// Leest een tekstbestand uit één map. De bestandsnaam komt van de gebruiker.
/// Opdracht: laat alleen bestanden toe die binnen de rootmap staan (ook in submappen).
/// Alles daarbuiten moet een ArgumentException geven: ook absolute paden, "..", en een zusterfolder
/// waarvan de naam met dezelfde letters begint als de rootmap.
/// </summary>
public sealed class DocumentStore(string rootDirectory)
{
    public string Read(string fileName)
    {
        // TODO oefening 3: deze code laat de gebruiker uit de map ontsnappen.
        var path = Path.Combine(rootDirectory, fileName);
        return File.ReadAllText(path);
    }
}
