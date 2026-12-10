using System.Globalization;

namespace TaskSummary.Cli.Configuration;

public sealed record ClaudeSetting(
    string CommandName,
    string Label,
    string EnvironmentVariable,
    string DefaultValue,
    Func<UserConfig, string?> SavedValue,
    Func<UserConfig, string?, UserConfig> WithValue)
{
    public static readonly ClaudeSetting Model = new(
        "model", "Claude model", "TSUMMARY_CLAUDE_MODEL", "claude-sonnet-5-5",
        config => config.ClaudeModel,
        (config, value) => config with { ClaudeModel = value });

    public static readonly ClaudeSetting Effort = new(
        "effort", "Claude effort", "TSUMMARY_CLAUDE_EFFORT", "high",
        config => config.ClaudeEffort,
        (config, value) => config with { ClaudeEffort = value });

    public static readonly ClaudeSetting MaxTokens = new(
        "max-tokens", "Claude max tokens", "TSUMMARY_CLAUDE_MAX_TOKENS", "16000",
        config => config.ClaudeMaxTokens?.ToString(CultureInfo.InvariantCulture),
        (config, value) => config with { ClaudeMaxTokens = value is null ? null : long.Parse(value, CultureInfo.InvariantCulture) });

    public static IReadOnlyList<ClaudeSetting> All { get; } = [Model, Effort, MaxTokens];

    public static ClaudeSetting Named(string commandName) => All.Single(setting => setting.CommandName == commandName);
}
