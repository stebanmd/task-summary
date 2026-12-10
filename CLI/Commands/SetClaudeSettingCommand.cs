using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Claude;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class SetClaudeSettingCommand(IAnsiConsole console, ConfigStore store) : Command<SetClaudeSettingCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "[value]")]
        [Description("The value to save.")]
        public string? Value { get; init; }

        [CommandOption("--reset")]
        [Description("Remove the saved value and use the default.")]
        public bool Reset { get; init; }

        public override ValidationResult Validate() => (Value, Reset) switch
        {
            (not null, true) => ValidationResult.Error("Pass either a value or --reset, not both."),
            (null, false) => ValidationResult.Error("Pass a value, or --reset to use the default."),
            ({ } value, _) when string.IsNullOrWhiteSpace(value) => ValidationResult.Error("The value cannot be empty."),
            _ => ValidationResult.Success(),
        };
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var setting = ClaudeSetting.Named(context.Name);
        if (settings.Reset)
        {
            store.Save(setting.WithValue(store.Load(), null));
            console.MarkupLineInterpolated($"[green]{setting.Label} reset to the default ({setting.DefaultValue}).[/]");
            return 0;
        }

        var value = settings.Value!.Trim();
        ClaudeSettings.Read(candidate => candidate == setting ? value : candidate.DefaultValue);
        store.Save(setting.WithValue(store.Load(), value));
        console.MarkupLineInterpolated($"[green]{setting.Label} saved:[/] {value}");
        return 0;
    }
}
