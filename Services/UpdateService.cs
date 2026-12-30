using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace LabCalculation.Services;

public class UpdateInfo
{
    public string Version { get; set; } = "";
    public string ReleaseNotes { get; set; } = "";
    public string DownloadUrl { get; set; } = "";
}

public class UpdateService
{
    private static readonly HttpClient Http = new();

    public UpdateService()
    {
        Http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "LabCalculation-Updater/1.0");
    }

    public async Task<UpdateInfo?> CheckForUpdateAsync()
    {
        var response = await Http.GetAsync(UpdateConfig.ApiUrl);

        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);

        var root = document.RootElement;

        string tag = root.GetProperty("tag_name").GetString() ?? "";
        string version = tag.TrimStart('v', 'V');

        string notes = root.TryGetProperty("body", out var body)
            ? body.GetString() ?? ""
            : "";

        if (!Version.TryParse(version, out var latest) ||
            !Version.TryParse(UpdateConfig.CurrentVersion, out var current))
        {
            throw new InvalidOperationException("Invalid version format.");
        }

        if (latest <= current)
            return null;

        string downloadUrl = "";

        if (root.TryGetProperty("assets", out var assets))
        {
            foreach (var asset in assets.EnumerateArray())
            {
                string name = asset.GetProperty("name").GetString() ?? "";

                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    downloadUrl = asset
                        .GetProperty("browser_download_url")
                        .GetString() ?? "";

                    break;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(downloadUrl))
        {
            throw new InvalidOperationException(
                "No Windows installer found in GitHub Release.");
        }

        return new UpdateInfo
        {
            Version = version,
            ReleaseNotes = notes,
            DownloadUrl = downloadUrl
        };
    }
}