using System.Globalization;
using System.Text.RegularExpressions;
using CyberAcademy.Application.Agenda;

namespace CyberAcademy.Infrastructure.Agenda;

/// <summary>Parses the session tables in agenda.md. The Markdown file stays the source of truth.</summary>
public static partial class MarkdownAgendaParser
{
    [GeneratedRegex(@"^S\d{2,3}$")]
    private static partial Regex SessionIdRegex();

    public static IReadOnlyList<AgendaSession> Parse(string markdown)
    {
        var sessions = new List<AgendaSession>();
        var module = "";

        foreach (var raw in markdown.Split('\n'))
        {
            var line = raw.TrimEnd('\r').Trim();
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                module = line[3..].Trim();
                continue;
            }
            if (!line.StartsWith('|'))
                continue;

            var cells = line.Trim('|').Split('|').Select(c => c.Trim()).ToArray();
            if (cells.Length < 7 || !SessionIdRegex().IsMatch(cells[0]))
                continue;

            if (!int.TryParse(cells[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var week))
                continue;

            sessions.Add(new AgendaSession(
                cells[0], week, module, cells[2], cells[3], cells[4],
                ParseDate(cells[5]), ParseDate(cells[6]),
                cells.Length > 7 ? cells[7] : ""));
        }
        return sessions;
    }

    private static DateOnly? ParseDate(string text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
}
