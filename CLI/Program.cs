using Spectre.Console;
using TaskSummary.Cli;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;

return TaskSummaryApp.Create(AnsiConsole.Console, ConfigStore.ForCurrentUser(), Console.In, token => GitHubClient.Connect(token)).Run(args);
