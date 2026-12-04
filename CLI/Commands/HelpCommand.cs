using Spectre.Console;
using Spectre.Console.Cli;

namespace TaskSummary.Cli.Commands;

public sealed class HelpCommand(IAnsiConsole console) : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        console.WriteLine(HelpDocs.Read());
        return 0;
    }
}
