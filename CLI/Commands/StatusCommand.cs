using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class StatusCommand(IAnsiConsole console, ConfigStore store) : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        Write(console, store);
        return 0;
    }

    public static void Write(IAnsiConsole console, ConfigStore store)
    {
        var config = store.Load();
        var table = new Table()
            .AddColumn("Setting")
            .AddColumn("Status")
            .AddRow(TokenKind.GitHub.Label(), TokenMarkup(store, config, TokenKind.GitHub))
            .AddRow(TokenKind.Ai.Label(), TokenMarkup(store, config, TokenKind.Ai))
            .AddRow("Current repository", RepositoryMarkup(config));
        foreach (var setting in ClaudeSetting.All)
        {
            table.AddRow(setting.Label, ClaudeMarkup(store, config, setting));
        }

        console.Write(table);
    }

    private static string TokenMarkup(ConfigStore store, UserConfig config, TokenKind kind) =>
        store.EnvironmentToken(kind) is not null ? $"[green]set by {kind.EnvironmentVariable()}[/]"
        : string.IsNullOrEmpty(kind.SavedValue(config)) ? "[yellow]not set[/]"
        : "[green]set[/]";

    private static string ClaudeMarkup(ConfigStore store, UserConfig config, ClaudeSetting setting)
    {
        var value = Markup.Escape(store.ClaudeValue(setting, config));
        return store.EnvironmentValue(setting.EnvironmentVariable) is not null ? $"{value} [grey](set by {setting.EnvironmentVariable})[/]"
            : string.IsNullOrWhiteSpace(setting.SavedValue(config)) ? $"{value} [grey](default)[/]"
            : value;
    }

    private static string RepositoryMarkup(UserConfig config) =>
        config.DescribeRepository() is { } repository ? $"[green]{Markup.Escape(repository)}[/]" : "[yellow]not set[/]";
}
