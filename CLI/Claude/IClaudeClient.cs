namespace TaskSummary.Cli.Claude;

public interface IClaudeClient
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken);
}
