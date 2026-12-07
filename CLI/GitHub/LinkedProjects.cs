using System.Globalization;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.GitHub;

public static class LinkedProjects
{
    public static IReadOnlyList<ProjectLink> Open(IEnumerable<GitHubProject> projects) =>
        projects
            .Where(project => !project.Closed)
            .OrderBy(project => project.Number)
            .Select(project => new ProjectLink(project.Number, project.Title))
            .ToList();

    public static ProjectLink Find(IEnumerable<GitHubProject> projects, string value)
    {
        var open = Open(projects);
        var matches = int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? open.Where(project => project.Number == number).ToList()
            : open.Where(project => string.Equals(project.Title, value, StringComparison.OrdinalIgnoreCase)).ToList();

        return matches switch
        {
            [var single] => single,
            [] => throw new TaskSummaryException($"Project not found: {value}"),
            _ => throw new TaskSummaryException($"Ambiguous project: {value} ({string.Join(", ", matches.Select(project => $"#{project.Number}"))})"),
        };
    }
}
