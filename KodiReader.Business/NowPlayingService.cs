using KodiReader.Data;
using KodiReader.Dto;

namespace KodiReader.Business;

/// <summary>Provides information about what Kodi is playing.</summary>
public sealed class NowPlayingService(KodiPlayerApi kodiPlayerApi, KodiLogReader kodiLogReader)
{
    private const string PluginScheme = "plugin://";

    /// <summary>Returns the playing item, or null when nothing is playing.</summary>
    /// <exception cref="KodiConnectionException">Kodi is not reachable or did not answer in time.</exception>
    /// <exception cref="KodiRpcException">Kodi answered with an error.</exception>
    public async Task<NowPlayingDto?> GetNowPlayingAsync(CancellationToken ct = default)
    {
        var item = await kodiPlayerApi.GetPlayingItemAsync(ct);
        return item is null ? null : NowPlayingMapper.ToDto(item with { File = ResolvePluginFile(item.File) });
    }

    // Add-ons (e.g. Stream Cinema) report a plugin:// path; the stream URL it was resolved to is only in the Kodi log.
    private string? ResolvePluginFile(string? file) =>
        file is not null && file.StartsWith(PluginScheme, StringComparison.OrdinalIgnoreCase)
            ? kodiLogReader.FindResolvedUrl(file) ?? file
            : file;
}
