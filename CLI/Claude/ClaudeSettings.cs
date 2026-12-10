using System.Globalization;
using Anthropic.Models.Beta.Messages;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Claude;

public sealed record ClaudeSettings(string Model, Effort Effort, long MaxTokens)
{
    private static readonly string[] _efforts = ["low", "medium", "high", "xhigh", "max"];

    public static ClaudeSettings Load(ConfigStore store)
    {
        var saved = store.Load();
        return Read(setting => store.ClaudeValue(setting, saved));
    }

    public static ClaudeSettings Read(Func<ClaudeSetting, string> lookup) =>
        new(lookup(ClaudeSetting.Model), ParseEffort(lookup(ClaudeSetting.Effort)), ParseMaxTokens(lookup(ClaudeSetting.MaxTokens)));

    private static Effort ParseEffort(string effort) =>
        _efforts.Contains(effort)
            ? Enum.Parse<Effort>(effort, ignoreCase: true)
            : throw new TaskSummaryException($"{ClaudeSetting.Effort.Label} must be one of: {string.Join(", ", _efforts)}.");

    private static long ParseMaxTokens(string maxTokens) =>
        long.TryParse(maxTokens, NumberStyles.None, CultureInfo.InvariantCulture, out var tokens) && tokens > 0
            ? tokens
            : throw new TaskSummaryException($"{ClaudeSetting.MaxTokens.Label} must be a positive whole number.");
}
