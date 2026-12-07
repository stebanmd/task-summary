using Anthropic.Models.Beta.Messages;

namespace TaskSummary.Cli.Claude;

public sealed record ClaudeSettings(string Model, Effort Effort, long MaxTokens)
{
    public const string ModelVariable = "TSUMMARY_CLAUDE_MODEL";
    public const string EffortVariable = "TSUMMARY_CLAUDE_EFFORT";
    public const string MaxTokensVariable = "TSUMMARY_CLAUDE_MAX_TOKENS";

    private static readonly string[] _efforts = ["low", "medium", "high", "xhigh", "max"];

    public static ClaudeSettings FromDotEnv(string dotEnvPath)
    {
        var file = DotEnv.Read(dotEnvPath);
        var defaults = DotEnv.ReadDefaults();
        return Read(name => new[] { Environment.GetEnvironmentVariable(name), file.GetValueOrDefault(name), defaults.GetValueOrDefault(name) }
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)));
    }

    public static ClaudeSettings Read(Func<string, string?> lookup)
    {
        var model = Required(lookup, ModelVariable);
        var effort = Required(lookup, EffortVariable);
        var maxTokens = Required(lookup, MaxTokensVariable);
        if (!_efforts.Contains(effort))
        {
            throw new TaskSummaryException($"{EffortVariable} must be one of: {string.Join(", ", _efforts)}.");
        }

        if (!long.TryParse(maxTokens, System.Globalization.NumberStyles.None, null, out var tokens) || tokens <= 0)
        {
            throw new TaskSummaryException($"{MaxTokensVariable} must be a positive whole number.");
        }

        return new ClaudeSettings(model, Enum.Parse<Effort>(effort, ignoreCase: true), tokens);
    }

    private static string Required(Func<string, string?> lookup, string name) =>
        lookup(name)?.Trim() is { Length: > 0 } value ? value : throw new TaskSummaryException($"Set {name} in .env.");
}
