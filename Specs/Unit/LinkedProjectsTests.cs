using TaskSummary.Cli;
using TaskSummary.Cli.Configuration;
using TaskSummary.Cli.GitHub;

namespace TaskSummary.Specs.Unit;

public sealed class LinkedProjectsTests
{
    [Fact]
    public void A_number_never_matches_a_title()
    {
        GitHubProject[] projects = [new(4, "2025", Closed: false)];

        var error = Assert.Throws<TaskSummaryException>(() => LinkedProjects.Find(projects, "2025"));

        Assert.Equal("Project not found: 2025", error.Message);
    }

    [Fact]
    public void Closed_projects_are_not_listed()
    {
        GitHubProject[] projects = [new(9, "Archive", Closed: true), new(3, "Roadmap", Closed: false)];

        Assert.Equal([new ProjectLink(3, "Roadmap")], LinkedProjects.Open(projects));
    }

    [Theory]
    [InlineData("9")]
    [InlineData("Archive")]
    public void Closed_projects_are_not_matched(string value)
    {
        GitHubProject[] projects = [new(9, "Archive", Closed: true)];

        Assert.Throws<TaskSummaryException>(() => LinkedProjects.Find(projects, value));
    }
}
