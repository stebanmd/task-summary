using TaskSummary.Cli;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Specs.Support;

public sealed class FakeGitHub : IGitHubClient
{
    public List<GitHubRepository> Repositories { get; } = [];

    public Dictionary<string, List<GitHubProject>> LinkedProjects { get; } = [];

    public bool RejectsToken { get; set; }

    public string? ConnectedToken { get; private set; }

    public FakeGitHub Connect(string token)
    {
        ConnectedToken = token;
        return this;
    }

    public Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync(CancellationToken cancellationToken)
    {
        ThrowIfTokenRejected();
        return Task.FromResult<IReadOnlyList<GitHubRepository>>(Repositories);
    }

    public Task<GitHubRepository> GetRepositoryAsync(string repository, CancellationToken cancellationToken)
    {
        ThrowIfTokenRejected();
        return Task.FromResult(Repositories.SingleOrDefault(candidate => candidate.FullName == repository)
            ?? throw TaskSummaryException.RepositoryNotFound(repository));
    }

    public Task<IReadOnlyList<GitHubProject>> ListLinkedProjectsAsync(string repository, CancellationToken cancellationToken)
    {
        ThrowIfTokenRejected();
        return Task.FromResult<IReadOnlyList<GitHubProject>>(LinkedProjects.GetValueOrDefault(repository) ?? []);
    }

    private void ThrowIfTokenRejected()
    {
        if (RejectsToken)
        {
            throw TaskSummaryException.InvalidGitHubToken();
        }
    }
}
