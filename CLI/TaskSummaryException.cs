namespace TaskSummary.Cli;

public sealed class TaskSummaryException(string message) : Exception(message)
{
    public static TaskSummaryException InvalidGitHubToken() => new("Invalid GitHub token.");

    public static TaskSummaryException RepositoryNotFound(string repository) => new($"Repository not found: {repository}");

    public static TaskSummaryException AiTokenNotSet() => new("AI token not set. Run tsummary config ai-token.");

    public static TaskSummaryException InvalidAiToken() => new("Invalid AI token.");

    public static TaskSummaryException ClaudeUnavailable() => new("Claude is unavailable right now. Try again later.");

    public static TaskSummaryException ClaudeUnreachable() => new("Could not reach Claude. Check your connection.");

    public static TaskSummaryException ClaudeDeclined() => new("Claude declined this request.");

    public static TaskSummaryException UnknownClaudeModel(string model) => new($"Claude does not know the model \"{model}\". Check TSUMMARY_CLAUDE_MODEL.");

    public static TaskSummaryException ClaudeRejectedSettings() =>
        new("Claude rejected the request. Check TSUMMARY_CLAUDE_MODEL, TSUMMARY_CLAUDE_EFFORT and TSUMMARY_CLAUDE_MAX_TOKENS.");
}
