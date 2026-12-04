namespace TaskSummary.Cli.Configuration;

public sealed record UserConfig(string? GitHubToken = null, string? AnthropicApiKey = null);
