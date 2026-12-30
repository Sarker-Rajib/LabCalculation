namespace LabCalculation.Services;

public static class UpdateConfig
{
    public const string GitHubOwner = "Sarker-Rajib";

    public const string GitHubRepo = "LabCalculation";

    public const string CurrentVersion = "1.0.1";

    public const string ApiUrl =
        $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases/latest";
}