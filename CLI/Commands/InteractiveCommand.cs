using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class InteractiveCommand(IAnsiConsole console, ConfigStore store) : Command
{
    private const string SetGitHubToken = "Set GitHub token";
    private const string SetAiToken = "Set AI token";
    private const string ShowHelp = "Show help";
    private const string Exit = "Exit";

    public static IReadOnlyList<string> MenuChoices { get; } = [SetGitHubToken, SetAiToken, ShowHelp, Exit];

    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        console.Write(new FigletText("tSummary").Color(Color.DodgerBlue1));
        console.MarkupLine("[bold]Welcome to Task Summary![/] Turn title-only GitHub tasks into detailed, estimated ones with Claude.");
        console.WriteLine();

        WriteStatus(store.Load());

        if (!console.Profile.Capabilities.Interactive)
        {
            console.MarkupLine("Run [bold]tsummary help[/] to see the commands.");
            return 0;
        }

        while (true)
        {
            var choice = console.Prompt(new SelectionPrompt<string>()
                .Title("What would you like to do?")
                .AddChoices(MenuChoices));

            switch (choice)
            {
                case SetGitHubToken:
                    SetToken(TokenKind.GitHub);
                    break;
                case SetAiToken:
                    SetToken(TokenKind.Ai);
                    break;
                case ShowHelp:
                    console.WriteLine(HelpDocs.Read());
                    break;
                default:
                    return 0;
            }
        }
    }

    private void SetToken(TokenKind kind)
    {
        var token = console.Prompt(new TextPrompt<string>($"{kind.Label()}:").Secret());
        if (new TokenWriter(console, store).Save(kind, token) == 0)
        {
            WriteStatus(store.Load());
        }
    }

    private void WriteStatus(UserConfig config)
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
