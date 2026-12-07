namespace TaskSummary.Cli;

public sealed class TaskSummaryException(string message) : Exception(message)
{
    public static TaskSummaryException InvalidGitHubToken() => new("Invalid GitHub token.");

    public static TaskSummaryException RepositoryNotFound(string repository) => new($"Repository not found: {repository}");
}
