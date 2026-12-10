using System.Reflection;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Commands;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Cli;

public static class TaskSummaryApp
{
    public static string Version { get; } =
        typeof(TaskSummaryApp).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

    public static ICommandApp Create(IAnsiConsole console, ConfigStore store, TextReader standardInput, Func<string, IGitHubClient> connectGitHub)
    {
        var app = new CommandApp<WelcomeCommand>();
        app.Configure(config =>
        {
            config.ConfigureConsole(console);
            config.SetApplicationName("tsummary");
            config.SetExceptionHandler((error, _) =>
            {
                console.MarkupLineInterpolated($"[red]{error.Message}[/]");
                return 1;
            });
            config.SetApplicationVersion(Version);
            config.Settings.Registrar.RegisterInstance(store);
            config.Settings.Registrar.RegisterInstance<TextReader>(standardInput);
            config.Settings.Registrar.RegisterInstance(connectGitHub);
            config.AddCommand<HelpCommand>("help").WithDescription("Show the Task Summary help.");
            config.AddCommand<StatusCommand>("status").WithDescription("Show what is configured.");
            config.AddBranch("config", branch =>
            {
                branch.SetDescription("Save or remove the tokens, the repository and the Claude settings Task Summary works with.");
                branch.SetDefaultCommand<ResetConfigCommand>();
                branch.AddCommand<SetTokenCommand>(SetTokenCommand.GitHubTokenCommandName)
                    .WithDescription("Save or remove your GitHub token.");
                branch.AddCommand<SetTokenCommand>(SetTokenCommand.AiTokenCommandName)
                    .WithDescription("Save or remove your Anthropic API key.");
                branch.AddCommand<SetRepositoryCommand>("repo")
                    .WithAlias("repository")
                    .WithDescription("Choose or remove the current repository and the project linked to it.");
                foreach (var setting in ClaudeSetting.All)
                {
                    branch.AddCommand<SetClaudeSettingCommand>(setting.CommandName)
                        .WithDescription($"Save or reset the {setting.Label}.");
                }
            });
        });
        return app;
    }
}
