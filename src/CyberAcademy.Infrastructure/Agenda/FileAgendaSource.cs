using CyberAcademy.Application.Agenda;
using Microsoft.Extensions.Logging;

namespace CyberAcademy.Infrastructure.Agenda;

/// <summary>Reads agenda.md from a configured path, or searches upward from the app directory.</summary>
public sealed class FileAgendaSource(string? configuredPath, string startDirectory, ILogger<FileAgendaSource> logger) : IAgendaSource
{
    public async Task<IReadOnlyList<AgendaSession>> LoadAsync(CancellationToken ct = default)
    {
        var path = Resolve();
        if (path is null)
        {
            logger.LogWarning("agenda.md not found; the agenda stays empty");
            return [];
        }
        var text = await File.ReadAllTextAsync(path, ct);
        return MarkdownAgendaParser.Parse(text);
    }

    private string? Resolve()
    {
        if (!string.IsNullOrWhiteSpace(configuredPath))
            return File.Exists(configuredPath) ? configuredPath : null;

        for (var dir = new DirectoryInfo(startDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "agenda.md");
            if (File.Exists(candidate))
                return candidate;
        }
        return null;
    }
}
