using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace TaskSummary.Cli.GitHub;

public sealed class GitHubClient(HttpClient http) : IGitHubClient
{
    private const string LinkedProjectsQuery = """
        query($owner: String!, $name: String!, $after: String) {
          repository(owner: $owner, name: $name) {
            projectsV2(first: 100, after: $after) {
              nodes { number title closed }
              pageInfo { hasNextPage endCursor }
            }
          }
        }
        """;

    private static readonly JsonSerializerOptions _restJson = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    private static readonly JsonSerializerOptions _graphQlJson = new(JsonSerializerDefaults.Web);

    public static GitHubClient Connect(string token, HttpMessageHandler? handler = null)
    {
        var http = handler is null ? new HttpClient() : new HttpClient(handler);
        http.BaseAddress = new Uri("https://api.github.com/");
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TaskSummary", null));
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        return new GitHubClient(http);
    }

    public async Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync(CancellationToken cancellationToken)
    {
        var repositories = new List<GitHubRepository>();
        var page = "user/repos?per_page=100&affiliation=owner,collaborator,organization_member";
        while (page is not null)
        {
            using var response = await http.GetAsync(page, cancellationToken);
            ThrowOnFailure(response);
            repositories.AddRange(await response.Content.ReadFromJsonAsync<List<GitHubRepository>>(_restJson, cancellationToken) ?? []);
            page = NextPage(response);
        }

        return repositories;
    }

    public async Task<GitHubRepository> GetRepositoryAsync(string repository, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync($"repos/{repository}", cancellationToken);
        ThrowOnFailure(response, repository);
        return await response.Content.ReadFromJsonAsync<GitHubRepository>(_restJson, cancellationToken)
            ?? throw TaskSummaryException.RepositoryNotFound(repository);
    }

    public async Task<IReadOnlyList<GitHubProject>> ListLinkedProjectsAsync(string repository, CancellationToken cancellationToken)
    {
        var owner = repository.Split('/')[0];
        var name = repository.Split('/')[1];
        var projects = new List<GitHubProject>();
        string? after = null;
        do
        {
            var request = new { query = LinkedProjectsQuery, variables = new { owner, name, after } };
            using var response = await http.PostAsJsonAsync("graphql", request, _graphQlJson, cancellationToken);
            ThrowOnFailure(response, repository);
            var body = await response.Content.ReadFromJsonAsync<LinkedProjectsResponse>(_graphQlJson, cancellationToken);
            var connection = body?.Data?.Repository?.ProjectsV2 ?? throw ProjectsQueryFailure(body, repository);
            projects.AddRange(connection.Nodes.OfType<GitHubProject>());
            after = connection.PageInfo.HasNextPage ? connection.PageInfo.EndCursor : null;
        }
        while (after is not null);

        return projects;
    }

    private static void ThrowOnFailure(HttpResponseMessage response, string? repository = null)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw TaskSummaryException.InvalidGitHubToken();
        }

        if (response.StatusCode == HttpStatusCode.NotFound && repository is not null)
        {
            throw TaskSummaryException.RepositoryNotFound(repository);
        }

        // TODO: rate limits (403/429 with x-ratelimit-reset or retry-after) show a generic HTTP error; give a clear "try again after" message if users hit them.
        response.EnsureSuccessStatusCode();
    }

    private static string? NextPage(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Link", out var links)
            ? links
                .SelectMany(link => link.Split(','))
                .Where(part => part.Contains("rel=\"next\""))
                .Select(part => part[(part.IndexOf('<') + 1)..part.IndexOf('>')])
                .FirstOrDefault()
            : null;

    private static TaskSummaryException ProjectsQueryFailure(LinkedProjectsResponse? body, string repository) =>
        body?.Errors?.FirstOrDefault() is { } error
            ? new TaskSummaryException(error.Message)
            : TaskSummaryException.RepositoryNotFound(repository);

    private sealed record LinkedProjectsResponse(LinkedProjectsData? Data, List<GraphQlError>? Errors);

    private sealed record LinkedProjectsData(RepositoryProjects? Repository);

    private sealed record RepositoryProjects(ProjectConnection? ProjectsV2);

    private sealed record ProjectConnection(List<GitHubProject?> Nodes, PageInfo PageInfo);

    private sealed record PageInfo(bool HasNextPage, string? EndCursor);

    private sealed record GraphQlError(string Message);
}
