using Serilog;

namespace CyberAcademy.Web;

/// <summary>Instellingen voor het logbestand: één bestand per dag, maximaal 25 bestanden (het oudste verdwijnt vanzelf).</summary>
public static class LoggingDefaults
{
    public const string DefaultPath = "logs/academy-.log";
    public const RollingInterval Interval = RollingInterval.Day;
    public const int RetainedFileCountLimit = 25;
    public const string ConfigKey = "Academy:LogPath";
    public const string OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}";
}
