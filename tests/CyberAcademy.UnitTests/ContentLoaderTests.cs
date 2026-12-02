using CyberAcademy.Domain;
using CyberAcademy.Infrastructure.Content;
using Xunit;

namespace CyberAcademy.UnitTests;

public class ContentLoaderTests
{
    [Fact]
    public void EmbeddedContent_IsValid_AndHasExpectedShape()
    {
        var content = ContentLoader.LoadEmbedded();

        Assert.NotEmpty(content.Skills);
        Assert.NotEmpty(content.Modules);

        var external = content.Modules.SelectMany(m => m.Steps).Where(s => s.Kind == StepKind.External).ToList();
        Assert.NotEmpty(external);
        Assert.All(external, s =>
        {
            Assert.True(Uri.TryCreate(s.Url, UriKind.Absolute, out var uri));
            Assert.Equal(Uri.UriSchemeHttps, uri!.Scheme);
        });
    }

    [Fact]
    public void EmbeddedContent_ContainsAllFourRequiredPlatforms()
    {
        var platforms = ContentLoader.LoadEmbedded().Modules.SelectMany(m => m.Steps).Select(s => s.Platform).ToHashSet();
        Assert.Contains(Platform.TryHackMe, platforms);
        Assert.Contains(Platform.HackTheBoxAcademy, platforms);
        Assert.Contains(Platform.PortSwigger, platforms);
        Assert.Contains(Platform.MicrosoftLearn, platforms);
    }

    [Fact]
    public void EmbeddedContent_NeverListsRetiredAz500()
    {
        var steps = ContentLoader.LoadEmbedded().Modules.SelectMany(m => m.Steps);
        Assert.DoesNotContain(steps, s => s.Certification == "AZ-500");
    }

    private const string Valid = """
        skills:
          - { id: s1, name: Skill one }
        modules:
          - id: m1
            title: Module
            order: 1
            steps:
              - id: st1
                kind: External
                platform: TryHackMe
                title: Room
                url: https://tryhackme.com/room
                skills: [s1]
        """;

    [Fact]
    public void Parse_ValidDocument_Succeeds()
    {
        var content = ContentLoader.Parse([Valid]);
        var step = Assert.Single(content.Modules.Single().Steps);
        Assert.Equal(Platform.TryHackMe, step.Platform);
        Assert.Equal("m1", step.ModuleId);
    }

    [Fact]
    public void Parse_UnknownSkill_IsRejected()
    {
        var ex = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([Valid.Replace("skills: [s1]", "skills: [nope]")]));
        Assert.Contains(ex.Errors, e => e.Contains("unknown skill 'nope'"));
    }

    [Fact]
    public void Parse_DuplicateStepIds_AreRejected()
    {
        var twice = Valid + Environment.NewLine + """
            modules2: ignored
            """;
        var doc2 = Valid.Replace("id: m1", "id: m2");
        var ex = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([Valid, doc2]));
        Assert.Contains(ex.Errors, e => e.Contains("Duplicate step id 'st1'"));
        Assert.Contains(ex.Errors, e => e.Contains("Duplicate skill id 's1'"));
        _ = twice;
    }

    [Theory]
    [InlineData("url: https://tryhackme.com/room", "url: http://tryhackme.com/room")]
    [InlineData("url: https://tryhackme.com/room", "url: javascript:alert(1)")]
    [InlineData("url: https://tryhackme.com/room", "url: not-a-url")]
    public void Parse_NonHttpsOrInvalidUrl_IsRejected(string from, string to)
    {
        var ex = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([Valid.Replace(from, to)]));
        Assert.Contains(ex.Errors, e => e.Contains("url"));
    }

    [Fact]
    public void Parse_InvalidEnumValue_IsRejected()
    {
        var ex = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([Valid.Replace("platform: TryHackMe", "platform: Udemy")]));
        Assert.Contains(ex.Errors, e => e.Contains("Invalid value 'Udemy'"));
    }

    [Fact]
    public void Parse_ExternalStepOnAcademyPlatform_IsRejected()
    {
        var ex = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([Valid.Replace("platform: TryHackMe", "platform: Academy")]));
        Assert.Contains(ex.Errors, e => e.Contains("cannot have platform Academy"));
    }
}
