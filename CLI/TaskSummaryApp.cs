using System.Reflection;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Commands;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Cli;

public static class TaskSummaryApp
{
    public static ICommandApp Create(IAnsiConsole console, ConfigStore store, TextReader standardInput, Func<string, IGitHubClient> connectGitHub)
    {
        var app = new CommandApp<InteractiveCommand>();
        app.Configure(config =>
        {
            config.ConfigureConsole(console);
            config.SetApplicationName("tsummary");
            config.SetExceptionHandler((error, _) =>
            {
                console.MarkupLineInterpolated($"[red]{error.Message}[/]");
                return 1;
            });
            config.SetApplicationVersion(typeof(TaskSummaryApp).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion);
            config.Settings.Registrar.RegisterInstance(store);
            config.Settings.Registrar.RegisterInstance<TextReader>(standardInput);
            config.Settings.Registrar.RegisterInstance(connectGitHub);
            config.AddCommand<HelpCommand>("help").WithDescription("Show the Task Summary help.");
            config.AddBranch("config", branch =>
            {
                branch.SetDescription("Save the tokens and the repository Task Summary works with.");
                branch.AddCommand<SetTokenCommand>(SetTokenCommand.GitHubTokenCommandName)
                    .WithDescription("Save your GitHub token.");
                branch.AddCommand<SetTokenCommand>(SetTokenCommand.AiTokenCommandName)
                    .WithDescription("Save your Anthropic API key.");
                branch.AddCommand<SetRepositoryCommand>("repo")
                    .WithAlias("repository")
                    .WithDescription("Choose the current repository and the project linked to it.");
            });
        });
        return app;
    }
}
