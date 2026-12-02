using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Agenda;
using CyberAcademy.Application.Catalog;
using CyberAcademy.Application.Challenges;
using CyberAcademy.Application.Dashboard;
using CyberAcademy.Application.Progress;
using CyberAcademy.Application.Quiz;
using CyberAcademy.Infrastructure.Agenda;
using CyberAcademy.Infrastructure.Content;
using CyberAcademy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CyberAcademy.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "Academy";

    public static IServiceCollection AddAcademy(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName) ?? "Data Source=academy.db";
        services.AddDbContext<AcademyDbContext>(o => o.UseSqlite(connectionString));
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ICatalogRepository, EfCatalogRepository>();
        services.AddScoped<IProgressRepository, EfProgressRepository>();
        services.AddScoped<ContentSeeder>();
        services.AddScoped<CatalogService>();
        services.AddScoped<ProgressService>();
        services.AddScoped<ISkillCatalog, EfSkillCatalog>();
        services.AddScoped<QuizService>();
        services.AddScoped<ChallengeService>();
        services.AddScoped<DashboardService>();
        services.AddSingleton<IQuizCatalog>(_ => QuizCatalog.LoadEmbedded(ContentLoader.LoadEmbedded()));
        services.AddSingleton<IChallengeCatalog>(_ => ChallengeCatalog.LoadEmbedded(ContentLoader.LoadEmbedded()));
        services.AddSingleton<IAgendaSource>(sp => new FileAgendaSource(
            configuration["Agenda:Path"], AppContext.BaseDirectory, sp.GetRequiredService<ILogger<FileAgendaSource>>()));
        services.AddSingleton<AgendaService>();
        return services;
    }

    /// <summary>Creates the database if needed and synchronises the catalogue. EnsureCreated is a deliberate MVP choice; migrations follow once the schema stabilises.</summary>
    public static async Task InitializeAcademyAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AcademyDbContext>();
        await db.Database.EnsureCreatedAsync(ct);
        var seeder = scope.ServiceProvider.GetRequiredService<ContentSeeder>();
        await seeder.SeedAsync(ContentLoader.LoadEmbedded(), ct);
    }
}
