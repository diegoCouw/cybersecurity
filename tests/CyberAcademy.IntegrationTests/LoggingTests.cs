using System.Text.RegularExpressions;
using Xunit;

namespace CyberAcademy.IntegrationTests;

public class LoggingTests : IClassFixture<AcademyFactory>
{
    private readonly AcademyFactory _factory;

    public LoggingTests(AcademyFactory factory) => _factory = factory;

    private static string ReadAllLogs(string directory)
    {
        var text = new System.Text.StringBuilder();
        foreach (var file in Directory.GetFiles(directory, "academy-*.log"))
        {
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream);
            text.Append(reader.ReadToEnd());
        }
        return text.ToString();
    }

    [Fact]
    public async Task Requests_AreWrittenToADailyLogFile()
    {
        var client = _factory.CreateSecureClient();
        await client.GetAsync("/health");

        Assert.True(Directory.Exists(_factory.LogDirectory));
        var files = Directory.GetFiles(_factory.LogDirectory, "academy-*.log");
        Assert.Single(files);
        Assert.Matches(@"academy-\d{8}\.log$", files[0]);
        Assert.Contains("/health", ReadAllLogs(_factory.LogDirectory));
    }

    [Fact]
    public void LogConfiguration_KeepsAtMost25Files_AndRollsDaily()
    {
        var json = File.ReadAllText(FindAppSettings());
        Assert.Matches(new Regex(@"""retainedFileCountLimit""\s*:\s*25\b"), json);
        Assert.Matches(new Regex(@"""rollingInterval""\s*:\s*""Day"""), json);
    }

    private static string FindAppSettings()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "src", "CyberAcademy.Web", "appsettings.json");
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        throw new FileNotFoundException("appsettings.json of the web project not found.");
    }
}
