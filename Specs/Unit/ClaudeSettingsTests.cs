using Anthropic.Models.Beta.Messages;
using TaskSummary.Cli;
using TaskSummary.Cli.Claude;
using TaskSummary.Cli.Configuration;
using TaskSummary.Specs.Support;

namespace TaskSummary.Specs.Unit;

public sealed class ClaudeSettingsTests
{
    private static readonly ClaudeSettings _settings = new("claude-opus-5-5", Effort.Xhigh, 32000);

    private readonly Dictionary<string, string> _environment = [];

    private ClaudeSettings LoadWithoutConfigFile() =>
        ClaudeSettings.Load(new ConfigStore(Path.Combine(Path.GetTempPath(), $"tsummary-unit-{Guid.NewGuid():N}"), _environment.GetValueOrDefault));

    [Fact]
    public void Without_a_config_file_the_built_in_defaults_are_used() =>
        Assert.Equal(new ClaudeSettings("claude-sonnet-5-5", Effort.High, 16000), LoadWithoutConfigFile());

    [Theory]
    [InlineData("fast")]
    [InlineData("High")]
    [InlineData("3")]
    public void An_unknown_effort_lists_the_allowed_ones(string effort)
    {
        _environment[ClaudeSetting.Effort.EnvironmentVariable] = effort;

        var error = Assert.Throws<TaskSummaryException>(LoadWithoutConfigFile);

        Assert.Equal("Claude effort must be one of: low, medium, high, xhigh, max.", error.Message);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.5")]
    public void Max_tokens_must_be_a_positive_whole_number(string maxTokens)
    {
        _environment[ClaudeSetting.MaxTokens.EnvironmentVariable] = maxTokens;

        var error = Assert.Throws<TaskSummaryException>(LoadWithoutConfigFile);

        Assert.Equal("Claude max tokens must be a positive whole number.", error.Message);
    }

    [Fact]
    public async Task An_unknown_model_names_the_model_and_how_to_change_it()
    {
        var anthropic = new FakeAnthropicApi();
        anthropic.AnswerWithStatus(404);

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() =>
            ClaudeClient.Connect("fake-ai-settings", _settings, anthropic).AskAsync("Say hello", CancellationToken.None));

        Assert.Equal("Claude does not know the model \"claude-opus-5-5\". Change it with tsummary config model.", error.Message);
    }

    [Fact]
    public async Task A_request_rejected_by_claude_points_to_the_settings()
    {
        var anthropic = new FakeAnthropicApi();
        anthropic.AnswerWithStatus(400);

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() =>
            ClaudeClient.Connect("fake-ai-settings", _settings, anthropic).AskAsync("Say hello", CancellationToken.None));

        Assert.Equal("Claude rejected the request. Check the Claude settings shown by tsummary status.", error.Message);
    }
}
