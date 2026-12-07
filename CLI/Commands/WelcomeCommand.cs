using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class WelcomeCommand(IAnsiConsole console, ConfigStore store) : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        console.Write(new FigletText("t-Summary").Color(Color.DodgerBlue1));
        console.MarkupLineInterpolated($"[bold]Welcome to Task Summary![/] [grey]v{TaskSummaryApp.Version}[/]");
        console.MarkupLine("Turn title-only GitHub tasks into detailed, estimated ones with Claude.");
        console.WriteLine();
        StatusCommand.Write(console, store.Load());
        console.MarkupLine("Run [bold]tsummary help[/] to see the commands.");
        return 0;
    }
}
