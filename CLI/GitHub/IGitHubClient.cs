namespace TaskSummary.Cli.GitHub;

public interface IGitHubClient
{
    Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync(CancellationToken cancellationToken);

    Task<GitHubRepository> GetRepositoryAsync(string repository, CancellationToken cancellationToken);

    Task<IReadOnlyList<GitHubProject>> ListLinkedProjectsAsync(string repository, CancellationToken cancellationToken);
}

public sealed record GitHubRepository(string FullName, bool Archived, DateTimeOffset? PushedAt);

public sealed record GitHubProject(int Number, string Title, bool Closed);
