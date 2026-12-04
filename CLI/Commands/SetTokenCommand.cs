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
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var target = context.Name == GitHubTokenCommandName ? TokenKind.GitHub : TokenKind.Ai;
        var token = settings.Token ?? ReadToken(target);
        return new TokenWriter(console, store).Save(target, token);
    }

    private string ReadToken(TokenKind target) =>
        console.Profile.Capabilities.Interactive
            ? console.Prompt(new TextPrompt<string>($"{target.Label()}:").Secret())
            : standardInput.ReadLine() ?? string.Empty;
}
