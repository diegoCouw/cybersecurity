using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace CyberAcademy.IntegrationTests;

/// <summary>Web application with its own throw-away SQLite database.</summary>
public sealed class AcademyFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"academy-test-{Guid.NewGuid():N}.db");

    public string LogDirectory { get; } = Path.Combine(Path.GetTempPath(), $"academy-logs-{Guid.NewGuid():N}");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Academy", $"Data Source={_dbPath}");
        builder.UseSetting(CyberAcademy.Web.LoggingDefaults.ConfigKey, Path.Combine(LogDirectory, "academy-.log"));
    }

    public HttpClient CreateSecureClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        SqliteConnection.ClearAllPools();
        try { if (Directory.Exists(LogDirectory)) Directory.Delete(LogDirectory, recursive: true); } catch (IOException) { /* best effort cleanup */ }
        foreach (var path in new[] { _dbPath, _dbPath + "-shm", _dbPath + "-wal" })
        {
            try { File.Delete(path); } catch (IOException) { /* best effort cleanup */ }
        }
    }
}
