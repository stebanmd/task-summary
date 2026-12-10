namespace TaskSummary.Cli.Configuration;

public sealed record UserConfig(
    string? GitHubToken = null,
    string? AnthropicApiKey = null,
    string? Repository = null,
    ProjectLink? Project = null,
    string? ClaudeModel = null,
    string? ClaudeEffort = null,
    long? ClaudeMaxTokens = null)
{
    public string? DescribeRepository() =>
        Repository is null ? null
        : Project is null ? Repository
        : $"{Repository} · {Project.Label()}";
}

public sealed record ProjectLink(int Number, string Title)
{
    public string Label() => $"{Title} (#{Number})";
}
