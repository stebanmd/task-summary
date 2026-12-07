using System.Text.RegularExpressions;

namespace TaskSummary.Cli.GitHub;

public static partial class RepositoryName
{
    public static bool IsValid(string value) => OwnerSlashName().IsMatch(value);

    [GeneratedRegex(@"^[A-Za-z0-9-]+/(?!\.\.?$)[A-Za-z0-9._-]+$")]
    private static partial Regex OwnerSlashName();
}
