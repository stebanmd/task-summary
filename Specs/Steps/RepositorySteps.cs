using System.Globalization;
using Reqnroll;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;
using TaskSummary.Specs.Support;

namespace TaskSummary.Specs.Steps;

[Binding]
public sealed class RepositorySteps(CliDriver cli)
{
    [Given("a GitHub token is saved")]
    public void GivenAGitHubTokenIsSaved()
    {
        if (string.IsNullOrEmpty(cli.Store.Load().GitHubToken))
        {
            cli.Store.Save(cli.Store.Load() with { GitHubToken = "fake-gh-repos" });
        }
    }

    [Given("no GitHub token is saved")]
    public void GivenNoGitHubTokenIsSaved() => Assert.Null(cli.Store.Load().GitHubToken);

    [Given("the terminal is not interactive")]
    public void GivenTheTerminalIsNotInteractive() => Assert.False(cli.Console.Profile.Capabilities.Interactive);

    [Given("GitHub rejects the saved token")]
    public void GivenGitHubRejectsTheSavedToken()
    {
        GivenAGitHubTokenIsSaved();
        cli.GitHub.RejectsToken = true;
    }

    [Given("the token can read {string}")]
    public void GivenTheTokenCanRead(string repository) => AddRepository(repository, archived: false, pushedAt: null);

    [Given("the token can read {string} pushed on {string}")]
    public void GivenTheTokenCanReadPushedOn(string repository, string date) =>
        AddRepository(repository, archived: false, DateTimeOffset.Parse(date, CultureInfo.InvariantCulture));

    [Given("the token can read the archived {string}")]
    public void GivenTheTokenCanReadTheArchived(string repository) => AddRepository(repository, archived: true, pushedAt: null);

    [Given("the token cannot read {word}")]
    public void GivenTheTokenCannotRead(string repository)
    {
        GivenAGitHubTokenIsSaved();
        Assert.DoesNotContain(cli.GitHub.Repositories, candidate => candidate.FullName == repository);
    }

    [Given("the token reads only archived repos")]
    public void GivenTheTokenReadsOnlyArchivedRepos() => AddRepository("acme/legacy", archived: true, pushedAt: null);

    [Given("{string} is linked to project {string} #{int}")]
    public void GivenIsLinkedToProject(string repository, string title, int number) =>
        LinkProject(repository, title, number);

    [Given("{string} is linked to project {string} #{int} and project {string} #{int}")]
    public void GivenIsLinkedToTwoProjects(string repository, string firstTitle, int firstNumber, string secondTitle, int secondNumber)
    {
        LinkProject(repository, firstTitle, firstNumber);
        LinkProject(repository, secondTitle, secondNumber);
    }

    [Given("{string} has no linked projects")]
    public void GivenHasNoLinkedProjects(string repository) => cli.GitHub.LinkedProjects.Remove(repository);

    [Given("the config has {word} with project {string} #{int}")]
    public void GivenTheConfigHasRepositoryWithProject(string repository, string title, int number) =>
        cli.Store.Save(cli.Store.Load() with { Repository = repository, Project = new ProjectLink(number, title) });

    [Given("the config has {word} with no project")]
    public void GivenTheConfigHasRepositoryWithNoProject(string repository) =>
        cli.Store.Save(cli.Store.Load() with { Repository = repository, Project = null });

    [Given("the config has no current repository")]
    public void GivenTheConfigHasNoCurrentRepository() => Assert.Null(cli.Store.Load().Repository);

    [When("I run {string} and pick {string}")]
    public void WhenIRunAndPick(string commandLine, string choice)
    {
        cli.QueueTypedText(choice);
        cli.Run(commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray());
    }

    [Then("the current repository is {string}")]
    public void ThenTheCurrentRepositoryIs(string repository) => Assert.Equal(repository, cli.Store.Load().Repository);

    [Then("the current repository is {string} with project #{int}")]
    public void ThenTheCurrentRepositoryIsWithProject(string repository, int number)
    {
        var config = cli.Store.Load();
        Assert.Equal(repository, config.Repository);
        Assert.Equal(number, config.Project?.Number);
    }

    [Then("the current repository is {string} with no project")]
    public void ThenTheCurrentRepositoryIsWithNoProject(string repository)
    {
        var config = cli.Store.Load();
        Assert.Equal(repository, config.Repository);
        Assert.Null(config.Project);
    }

    [Then("no current repository is saved")]
    public void ThenNoCurrentRepositoryIsSaved()
    {
        var config = cli.Store.Load();
        Assert.Null(config.Repository);
        Assert.Null(config.Project);
    }

    [Then("the picker lists {string} then {string}")]
    public void ThenThePickerListsThen(string first, string second) => AssertListedInOrder(first, second);

    [Then("the picker lists {string}, {string} and {string} in that order")]
    public void ThenThePickerListsInThatOrder(string first, string second, string third) => AssertListedInOrder(first, second, third);

    [Then("the picker does not list {string}")]
    public void ThenThePickerDoesNotList(string choice) => Assert.DoesNotContain(choice, cli.Output);

    [Then("GitHub was called with the token {string}")]
    public void ThenGitHubWasCalledWithTheToken(string token) => Assert.Equal(token, cli.GitHub.ConnectedToken);

    private void AddRepository(string repository, bool archived, DateTimeOffset? pushedAt)
    {
        if (cli.Store.EnvironmentToken(TokenKind.GitHub) is null)
        {
            GivenAGitHubTokenIsSaved();
        }

        cli.GitHub.Repositories.Add(new GitHubRepository(repository, archived, pushedAt));
    }

    private void LinkProject(string repository, string title, int number)
    {
        if (!cli.GitHub.LinkedProjects.TryGetValue(repository, out var projects))
        {
            projects = [];
            cli.GitHub.LinkedProjects[repository] = projects;
        }

        projects.Add(new GitHubProject(number, title, Closed: false));
    }

    private void AssertListedInOrder(params string[] choices)
    {
        var positions = choices.Select(choice => cli.Output.IndexOf(choice, StringComparison.Ordinal)).ToList();
        Assert.All(positions.Zip(choices), entry => Assert.True(entry.First >= 0, $"The picker does not list '{entry.Second}'."));
        Assert.Equal(positions.Order(), positions);
    }
}
