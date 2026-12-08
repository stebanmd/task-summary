using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Cli.Commands;

public sealed class SetRepositoryCommand(IAnsiConsole console, ConfigStore store, Func<string, IGitHubClient> connectGitHub)
    : AsyncCommand<SetRepositoryCommand.Settings>
{
    private const string NoProject = "No project";

    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "[repository]")]
        [Description("The repository as owner/repo. Omit it to pick one from the repositories your GitHub token can read.")]
        public string? Repository { get; init; }

        [CommandOption("--project <PROJECT>")]
        [Description("The number or title of a project linked to the repository.")]
        public string? Project { get; init; }

        [CommandOption("--reset")]
        [Description("Remove the saved repository and project.")]
        public bool Reset { get; init; }

        public override ValidationResult Validate() =>
            (Repository is not null || Project is not null) && Reset
                ? ValidationResult.Error("Pass either a repository or --reset, not both.")
                : ValidationResult.Success();
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (settings.Reset)
        {
            store.Save(store.Load() with { Repository = null, Project = null });
            console.MarkupLine("[green]Current repository removed.[/]");
            return 0;
        }

        var interactive = console.Profile.Capabilities.Interactive;
        if (settings.Repository is null && (settings.Project is not null || !interactive))
        {
            throw new TaskSummaryException("Missing repository: expected owner/repo.");
        }

        if (settings.Repository is not null && !RepositoryName.IsValid(settings.Repository))
        {
            throw new TaskSummaryException("Invalid repository: expected owner/repo.");
        }

        var config = store.Load();
        var gitHubToken = store.Token(TokenKind.GitHub, config);
        if (string.IsNullOrEmpty(gitHubToken))
        {
            throw new TaskSummaryException("Missing GitHub token.");
        }

        var gitHub = connectGitHub(gitHubToken);
        var repository = settings.Repository is null
            ? await PickRepositoryAsync(gitHub, cancellationToken)
            : (await gitHub.GetRepositoryAsync(settings.Repository, cancellationToken)).FullName;
        var project = await ChooseProjectAsync(gitHub, repository, settings.Project, interactive, cancellationToken);

        var saved = config with { Repository = repository, Project = project };
        store.Save(saved);
        console.MarkupLineInterpolated($"[green]Current repository saved:[/] {saved.DescribeRepository()}{(project is null ? " (no project)" : "")}");
        return 0;
    }

    private async Task<string> PickRepositoryAsync(IGitHubClient gitHub, CancellationToken cancellationToken)
    {
        var repositories = (await gitHub.ListRepositoriesAsync(cancellationToken))
            .Where(repository => !repository.Archived)
            .OrderByDescending(repository => repository.PushedAt)
            .Select(repository => repository.FullName)
            .ToList();
        if (repositories.Count == 0)
        {
            throw new TaskSummaryException("No repositories.");
        }

        return await console.PromptAsync(
            new SelectionPrompt<string>()
                .Title("Which repository?")
                .EnableSearch()
                .UseConverter(Markup.Escape)
                .AddChoices(repositories),
            cancellationToken);
    }

    private async Task<ProjectLink?> ChooseProjectAsync(IGitHubClient gitHub, string repository, string? requested, bool interactive, CancellationToken cancellationToken)
    {
        if (requested is not null)
        {
            return LinkedProjects.Find(await gitHub.ListLinkedProjectsAsync(repository, cancellationToken), requested);
        }

        if (!interactive)
        {
            return null;
        }

        var projects = LinkedProjects.Open(await gitHub.ListLinkedProjectsAsync(repository, cancellationToken));
        if (projects.Count == 0)
        {
            console.MarkupLineInterpolated($"No projects linked to {repository}.");
            return null;
        }

        var choice = await console.PromptAsync(
            new SelectionPrompt<string>()
                .Title("Which project?")
                .EnableSearch()
                .UseConverter(Markup.Escape)
                .AddChoices(projects.Select(project => project.Label()).Append(NoProject)),
            cancellationToken);
        return projects.FirstOrDefault(project => project.Label() == choice);
    }
}
