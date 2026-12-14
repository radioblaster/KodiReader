using System.Text.RegularExpressions;
using Serilog;

namespace KodiReader.Data;

/// <summary>
/// Reads the Kodi log to find the stream URL that an add-on resolved a plugin:// path to.
/// Kodi keeps reporting the plugin:// path, so the log is the only place with the real URL.
/// </summary>
public sealed partial class KodiLogReader(KodiSettings settings)
{
    private const string OpenFileMarker = "VideoPlayer::OpenFile: ";

    /// <summary>
    /// Returns the URL the add-on logged (e.g. Stream Cinema: "[SC] resolve: http://...") right before
    /// Kodi last opened <paramref name="pluginPath"/>, or null when the log has none.
    /// </summary>
    public string? FindResolvedUrl(string pluginPath)
    {
        List<string> lines = ReadLines();
        int openIndex = lines.FindLastIndex(line => line.EndsWith(OpenFileMarker + pluginPath, StringComparison.Ordinal));
        if (openIndex < 0)
            return null;

        // Look back only to the previous OpenFile, so a URL from an earlier playback is never used.
        for (int i = openIndex - 1; i >= 0 && !lines[i].Contains(OpenFileMarker, StringComparison.Ordinal); i--)
        {
            Match match = ResolvedUrlRegex().Match(lines[i]);
            if (match.Success)
                return match.Groups["url"].Value;
        }

        return null;
    }

    // Kodi keeps the log open for writing, so it has to be opened with shared write access.
    private List<string> ReadLines()
    {
        string path = settings.ExpandedLogPath;
        var lines = new List<string>();
        if (!File.Exists(path))
            return lines;

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            while (reader.ReadLine() is { } line)
                lines.Add(line);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Warning(ex, "Reading the Kodi log {Path} failed", path);
        }

        return lines;
    }

    [GeneratedRegex(@"resolve: (?<url>https?://\S+)")]
    private static partial Regex ResolvedUrlRegex();
}
