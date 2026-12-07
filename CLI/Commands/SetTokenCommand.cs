using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class SetTokenCommand(IAnsiConsole console, ConfigStore store, TextReader standardInput) : Command<SetTokenCommand.Settings>
{
    public const string GitHubTokenCommandName = "gh-token";
    public const string AiTokenCommandName = "ai-token";

    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "[token]")]
        [Description("The token. Omit it to type it at a hidden prompt instead of leaving it in your shell history.")]
        public string? Token { get; init; }

        [CommandOption("--reset")]
        [Description("Remove the saved token.")]
        public bool Reset { get; init; }

        public override ValidationResult Validate() =>
            Token is not null && Reset ? ValidationResult.Error("Pass either a token or --reset, not both.") : ValidationResult.Success();
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var target = context.Name == GitHubTokenCommandName ? TokenKind.GitHub : TokenKind.Ai;
        if (settings.Reset)
        {
            store.Save(target.WithValue(store.Load(), null));
            console.MarkupLineInterpolated($"[green]{target.Label()} removed.[/]");
            return 0;
        }

        var token = (settings.Token ?? ReadToken(target)).Trim();
        if (token.Length == 0)
        {
            console.MarkupLine("[red]Token cannot be empty.[/]");
            return 1;
        }

        store.Save(target.WithValue(store.Load(), token));
        console.MarkupLineInterpolated($"[green]{target.Label()} saved[/] to {store.FilePath}");
        return 0;
    }

    private string ReadToken(TokenKind target)
    {
        if (!console.Profile.Capabilities.Interactive)
        {
            return standardInput.ReadLine() ?? string.Empty;
        }

        console.MarkupLine("[grey]Press Ctrl+C to cancel and keep the saved token.[/]");
        return console.Prompt(new TextPrompt<string>($"{target.Label()}:").Secret());
    }
}
