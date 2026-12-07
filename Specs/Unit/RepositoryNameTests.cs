using TaskSummary.Cli.GitHub;

namespace TaskSummary.Specs.Unit;

public sealed class RepositoryNameTests
{
    [Theory]
    [InlineData("acme/web")]
    [InlineData("acme/web.site")]
    public void Accepts_owner_slash_name(string value) => Assert.True(RepositoryName.IsValid(value));

    [Theory]
    [InlineData("")]
    [InlineData("acme")]
    [InlineData("/web")]
    [InlineData("acme/")]
    [InlineData("acme/web/extra")]
    [InlineData("acme/my web")]
    [InlineData(" acme/web")]
    [InlineData("acme/..")]
    public void Rejects_anything_else(string value) => Assert.False(RepositoryName.IsValid(value));
}
