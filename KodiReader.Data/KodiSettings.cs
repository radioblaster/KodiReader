namespace KodiReader.Data;

/// <summary>Kodi JSON-RPC connection and log location (bound from the "Kodi" section of appsettings.json).</summary>
public sealed class KodiSettings
{
    public string Host { get; set; } = "127.0.0.1";

    public int Port { get; set; } = 9090;

    public int TimeoutSeconds { get; set; } = 3;

    /// <summary>Path to kodi.log; environment variables such as %APPDATA% are expanded.</summary>
    public string LogPath { get; set; } = @"%APPDATA%\Kodi\kodi.log";

    public Uri WebSocketUri => new($"ws://{Host}:{Port}/jsonrpc");

    public TimeSpan Timeout => TimeSpan.FromSeconds(TimeoutSeconds);

    public string ExpandedLogPath => Environment.ExpandEnvironmentVariables(LogPath);
}
