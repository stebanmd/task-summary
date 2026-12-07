using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class ResetConfigCommand(IAnsiConsole console, ConfigStore store, TextReader standardInput) : Command<ResetConfigCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--reset")]
        [Description("Remove all saved settings, after a confirmation.")]
        public bool Reset { get; init; }
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (!settings.Reset)
        {
            throw new TaskSummaryException("Missing command. Run tsummary config --help to see the commands.");
        }

        console.MarkupLine("[yellow]This removes your GitHub token, AI token and current repository.[/]");
        if (!Confirmed())
        {
            console.MarkupLine("Reset cancelled.");
            return 1;
        }

        store.Delete();
        console.MarkupLine("[green]All settings removed.[/]");
        return 0;
    }

    private bool Confirmed()
    {
        if (console.Profile.Capabilities.Interactive)
        {
            return console.Confirm("Remove all settings?", defaultValue: false);
        }

        console.MarkupLine("Remove all settings? [[y/N]]");
        return standardInput.ReadLine()?.Trim().ToLowerInvariant() is "y" or "yes";
    }
}
