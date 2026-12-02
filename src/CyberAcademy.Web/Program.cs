using CyberAcademy.Application;
using CyberAcademy.Infrastructure;
using CyberAcademy.Web;
using CyberAcademy.Web.Components;
using Serilog;

// Startlogger: vangt ook fouten tijdens het opstarten op. Schrijft naar hetzelfde dagbestand als de hoofdlogger
// (shared: true staat meerdere schrijvers toe) zodat een crash bij het starten niet alleen op de console staat.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(LoggingDefaults.DefaultPath, rollingInterval: LoggingDefaults.Interval, retainedFileCountLimit: LoggingDefaults.RetainedFileCountLimit, shared: true, outputTemplate: LoggingDefaults.OutputTemplate)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // preserveStaticLogger: several hosts can live in one process (integration tests).
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console()
        .WriteTo.File(
            context.Configuration[LoggingDefaults.ConfigKey] ?? LoggingDefaults.DefaultPath,
            rollingInterval: LoggingDefaults.Interval,
            retainedFileCountLimit: LoggingDefaults.RetainedFileCountLimit,
            shared: true,
            outputTemplate: LoggingDefaults.OutputTemplate), preserveStaticLogger: true);

    builder.Services.AddRazorComponents().AddInteractiveServerComponents();
    builder.Services.AddAcademy(builder.Configuration);

    var app = builder.Build();
    await app.Services.InitializeAcademyAsync();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        app.UseHsts();
    }

    app.Use(async (context, next) =>
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Referrer-Policy"] = "no-referrer";
        await next();
    });

    // Met preserveStaticLogger blijft Log.Logger de startlogger; daarom expliciet de hoofdlogger gebruiken.
    app.UseSerilogRequestLogging(options => options.Logger = app.Services.GetRequiredService<Serilog.ILogger>());
    app.UseHttpsRedirection();
    app.UseAntiforgery();
    app.MapStaticAssets();

    app.MapGet("/health", () => Results.Ok(new { status = "ok", app = AppInfo.Name }));
    app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
