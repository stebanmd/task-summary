using System.Net;
using System.Text;
using TaskSummary.Cli;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Specs.Unit;

public sealed class GitHubClientTests
{
    private const string Token = "fake-gh-unit";

    [Fact]
    public async Task Reads_every_page_of_the_repository_list()
    {
        var handler = new StubHttpHandler(request => request.RequestUri!.Query.Contains("page=2")
            ? Json("""[{ "full_name": "acme/api", "archived": true, "pushed_at": "2026-12-02T10:00:00Z" }]""")
            : Json(
                """[{ "full_name": "acme/web", "archived": false, "pushed_at": null }]""",
                ("Link", "<https://api.github.com/user/repos?per_page=100&page=2>; rel=\"next\", <https://api.github.com/user/repos?per_page=100&page=2>; rel=\"last\"")));

        var repositories = await GitHubClient.Connect(Token, handler).ListRepositoriesAsync(CancellationToken.None);

        Assert.Equal(
            [new GitHubRepository("acme/web", false, null), new GitHubRepository("acme/api", true, DateTimeOffset.Parse("2026-12-02T10:00:00Z"))],
            repositories);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task A_rejected_token_becomes_an_invalid_token_failure_that_does_not_show_it()
    {
        var client = GitHubClient.Connect(Token, new StubHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)));

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() => client.ListRepositoriesAsync(CancellationToken.None));

        Assert.Equal("Invalid GitHub token.", error.Message);
        Assert.DoesNotContain(Token, error.Message);
    }

    [Fact]
    public async Task An_unknown_repository_becomes_a_not_found_failure_that_does_not_show_the_token()
    {
        var client = GitHubClient.Connect(Token, new StubHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)));

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() => client.GetRepositoryAsync("acme/ghost", CancellationToken.None));

        Assert.Equal("Repository not found: acme/ghost", error.Message);
        Assert.DoesNotContain(Token, error.Message);
    }

    [Fact]
    public async Task Reads_every_page_of_the_linked_projects()
    {
        var handler = new StubHttpHandler(request => request.Content!.ReadAsStringAsync().Result.Contains("\"after\":\"cursor-1\"")
            ? Json("""{ "data": { "repository": { "projectsV2": { "nodes": [{ "number": 7, "title": "Bugs", "closed": true }], "pageInfo": { "hasNextPage": false, "endCursor": null } } } } }""")
            : Json("""{ "data": { "repository": { "projectsV2": { "nodes": [{ "number": 3, "title": "Roadmap", "closed": false }, null], "pageInfo": { "hasNextPage": true, "endCursor": "cursor-1" } } } } }"""));

        var projects = await GitHubClient.Connect(Token, handler).ListLinkedProjectsAsync("acme/web", CancellationToken.None);

        Assert.Equal([new GitHubProject(3, "Roadmap", false), new GitHubProject(7, "Bugs", true)], projects);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task A_projects_query_error_shows_the_message_from_GitHub()
    {
        const string MissingScope = "Your token has not been granted the required scopes to execute this query. The 'projectsV2' field requires one of the following scopes: ['read:project'].";
        var client = GitHubClient.Connect(Token, new StubHttpHandler(_ => Json($$"""{ "errors": [{ "type": "INSUFFICIENT_SCOPES", "message": "{{MissingScope}}" }] }""")));

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() => client.ListLinkedProjectsAsync("acme/web", CancellationToken.None));

        Assert.Equal(MissingScope, error.Message);
    }

    private static HttpResponseMessage Json(string body, params (string Name, string Value)[] headers)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        foreach (var (name, value) in headers)
        {
            response.Headers.Add(name, value);
        }

        return response;
    }
}
