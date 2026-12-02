using CyberAcademy.Application.Agenda;
using CyberAcademy.Infrastructure.Agenda;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class MarkdownAgendaParserTests
{
    private const string Sample = """
        # Agenda: sessies

        ## M0 Start

        | ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
        |---|---|---|---|---|---|---|---|
        | S01 | 1 | Accounts aanmaken | - | Accounts aangemaakt | 2026-12-03 | 2026-12-04 | gelukt |
        | S02 | 1 | Kennismaking 🔔 Signaal | TryHackMe | Rooms | | | |

        ## M1 Fundamentals

        | ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
        |---|---|---|---|---|---|---|---|
        | S03 | 2 | Netwerkbasis | THM | Rooms | 2026-13-45 | | |
        | S04 | x | Kapotte week | THM | Rooms | | | |
        """;

    [Fact]
    public void Parses_SessionsWithModuleAndDates()
    {
        var sessions = MarkdownAgendaParser.Parse(Sample);

        Assert.Equal(["S01", "S02", "S03"], sessions.Select(s => s.Id).ToArray());
        var first = sessions[0];
        Assert.Equal("M0 Start", first.Module);
        Assert.Equal(new DateOnly(2026, 12, 3), first.Planned);
        Assert.Equal(new DateOnly(2026, 12, 4), first.Done);
        Assert.Equal("gelukt", first.Note);
        Assert.Equal(SessionState.Done, first.State);
    }

    [Fact]
    public void EmptyDates_MeanOpen_AndSignalIsDetected()
    {
        var second = MarkdownAgendaParser.Parse(Sample)[1];
        Assert.Equal(SessionState.Open, second.State);
        Assert.True(second.HasSignal);
        Assert.Equal("M0 Start", second.Module);
    }

    [Fact]
    public void InvalidDate_BecomesNull_AndInvalidRowsAreSkipped()
    {
        var sessions = MarkdownAgendaParser.Parse(Sample);
        Assert.Null(sessions.Single(s => s.Id == "S03").Planned);
        Assert.DoesNotContain(sessions, s => s.Id == "S04");
        Assert.Equal("M1 Fundamentals", sessions.Single(s => s.Id == "S03").Module);
    }

    [Fact]
    public void HeaderAndSeparatorRows_AreIgnored() =>
        Assert.Empty(MarkdownAgendaParser.Parse("| ID | Wk |\n|---|---|\n"));

    [Fact]
    public void Handles_WindowsLineEndings() =>
        Assert.Equal(3, MarkdownAgendaParser.Parse(Sample.Replace("\n", "\r\n")).Count);

    [Fact]
    public void RealAgendaFile_ParsesAllSessions_WhenPresent()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "agenda.md"))) dir = dir.Parent;
        Assert.NotNull(dir);

        var sessions = MarkdownAgendaParser.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "agenda.md")));
        Assert.True(sessions.Count >= 90);
        Assert.Equal(sessions.Count, sessions.Select(s => s.Id).Distinct().Count());
        Assert.All(sessions, s => Assert.False(string.IsNullOrWhiteSpace(s.Goal)));
    }
}

public class AgendaServiceTests
{
    private static AgendaSession S(string id, string? planned = null, string? done = null) =>
        new(id, 1, "M", "goal " + id, "", "", planned is null ? null : DateOnly.Parse(planned), done is null ? null : DateOnly.Parse(done), "");

    [Fact]
    public async Task WeeklyGoal_CountsOnlyCurrentWeek()
    {
        // 2026-12-02 is a Wednesday; the week runs 2026-11-30 .. 2026-12-06.
        var clock = new FakeClock(new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero));
        var service = new AgendaService(new FakeAgendaSource(
        [
            S("S01", done: "2026-11-29"),
            S("S02", done: "2026-11-30"),
            S("S03", planned: "2026-12-05"),
            S("S04", planned: "2026-12-07"),
            S("S05", planned: "2026-12-01", done: "2026-12-01"),
        ]), clock);

        var goal = await service.GetWeeklyGoalAsync();

        Assert.Equal(2, goal.Target);
        Assert.Equal(2, goal.DoneThisWeek);
        Assert.Equal(1, goal.PlannedThisWeek);
        Assert.True(goal.Reached);
    }

    [Fact]
    public async Task NextSession_IsFirstNotDone()
    {
        var service = new AgendaService(new FakeAgendaSource([S("S01", done: "2026-11-01"), S("S02", planned: "2026-12-10"), S("S03")]),
            new FakeClock(DateTimeOffset.UtcNow));
        Assert.Equal("S02", (await service.GetNextSessionAsync())!.Id);
    }

    [Fact]
    public async Task NextSession_IsNull_WhenEverythingDone()
    {
        var service = new AgendaService(new FakeAgendaSource([S("S01", done: "2026-11-01")]), new FakeClock(DateTimeOffset.UtcNow));
        Assert.Null(await service.GetNextSessionAsync());
    }
}
