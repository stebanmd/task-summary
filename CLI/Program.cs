using Spectre.Console;
using TaskSummary.Cli;
using TaskSummary.Cli.Configuration;

return TaskSummaryApp.Create(AnsiConsole.Console, ConfigStore.ForCurrentUser(), Console.In).Run(args);
