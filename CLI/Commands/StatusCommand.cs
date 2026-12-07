using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class StatusCommand(IAnsiConsole console, ConfigStore store) : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        Write(console, store.Load());
        return 0;
    }

    public static void Write(IAnsiConsole console, UserConfig config)
    {
        var table = new Table()
            .AddColumn("Setting")
            .AddColumn("Status")
            .AddRow(TokenKind.GitHub.Label(), StatusMarkup(config.GitHubToken))
            .AddRow(TokenKind.Ai.Label(), StatusMarkup(config.AnthropicApiKey))
            .AddRow("Current repository", RepositoryMarkup(config));
        console.Write(table);
    }

    private static string StatusMarkup(string? token) =>
        string.IsNullOrEmpty(token) ? "[yellow]not set[/]" : "[green]set[/]";

    private static string RepositoryMarkup(UserConfig config) =>
        config.DescribeRepository() is { } repository ? $"[green]{Markup.Escape(repository)}[/]" : "[yellow]not set[/]";
}
