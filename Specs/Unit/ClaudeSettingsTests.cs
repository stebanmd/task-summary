using Anthropic.Models.Beta.Messages;
using TaskSummary.Cli;
using TaskSummary.Cli.Claude;
using TaskSummary.Specs.Support;

namespace TaskSummary.Specs.Unit;

public sealed class ClaudeSettingsTests : IDisposable
{
    private readonly string _dotEnvPath = Path.Combine(Path.GetTempPath(), $"tsummary-dotenv-{Guid.NewGuid():N}");

    private readonly Dictionary<string, string?> _values = new()
    {
        [ClaudeSettings.ModelVariable] = "claude-opus-5-5",
        [ClaudeSettings.EffortVariable] = "xhigh",
        [ClaudeSettings.MaxTokensVariable] = "32000",
    };

    [Fact]
    public void Reads_model_effort_and_max_tokens_from_the_dot_env_file()
    {
        File.WriteAllLines(_dotEnvPath,
        [
            "# Claude settings",
            "",
            "TSUMMARY_CLAUDE_MODEL=\"claude-opus-5-5\"",
            " TSUMMARY_CLAUDE_EFFORT = xhigh ",
            "export TSUMMARY_CLAUDE_MAX_TOKENS=32000",
        ]);

        Assert.Equal(new ClaudeSettings("claude-opus-5-5", Effort.Xhigh, 32000), ClaudeSettings.FromDotEnv(_dotEnvPath));
    }

    [Fact]
    public void An_environment_variable_wins_over_the_dot_env_file()
    {
        File.WriteAllLines(_dotEnvPath, ["TSUMMARY_CLAUDE_MODEL=claude-opus-5-5", "TSUMMARY_CLAUDE_EFFORT=low", "TSUMMARY_CLAUDE_MAX_TOKENS=1000"]);
        Environment.SetEnvironmentVariable(ClaudeSettings.ModelVariable, "claude-haiku-5-5");
        try
        {
            Assert.Equal("claude-haiku-5-5", ClaudeSettings.FromDotEnv(_dotEnvPath).Model);
        }
        finally
        {
            Environment.SetEnvironmentVariable(ClaudeSettings.ModelVariable, null);
        }
    }

    [Fact]
    public void Without_a_dot_env_file_the_built_in_defaults_are_used() =>
        Assert.Equal(new ClaudeSettings("claude-sonnet-5-5", Effort.High, 16000), ClaudeSettings.FromDotEnv(_dotEnvPath));

    [Fact]
    public void A_blank_value_in_the_dot_env_file_falls_back_to_the_default()
    {
        File.WriteAllLines(_dotEnvPath, ["TSUMMARY_CLAUDE_MODEL=", "TSUMMARY_CLAUDE_EFFORT=low"]);

        Assert.Equal(new ClaudeSettings("claude-sonnet-5-5", Effort.Low, 16000), ClaudeSettings.FromDotEnv(_dotEnvPath));
    }

    [Fact]
    public void A_missing_dot_env_file_reads_as_empty() => Assert.Empty(DotEnv.Read(_dotEnvPath));

    [Theory]
    [InlineData(ClaudeSettings.ModelVariable)]
    [InlineData(ClaudeSettings.EffortVariable)]
    [InlineData(ClaudeSettings.MaxTokensVariable)]
    public void A_missing_or_blank_value_names_the_variable_to_set(string variable)
    {
        foreach (var missing in new[] { null, "  " })
        {
            _values[variable] = missing;

            var error = Assert.Throws<TaskSummaryException>(() => ClaudeSettings.Read(_values.GetValueOrDefault));

            Assert.Equal($"Set {variable} in .env.", error.Message);
        }
    }

    [Theory]
    [InlineData("fast")]
    [InlineData("High")]
    [InlineData("3")]
    public void An_unknown_effort_lists_the_allowed_ones(string effort)
    {
        _values[ClaudeSettings.EffortVariable] = effort;

        var error = Assert.Throws<TaskSummaryException>(() => ClaudeSettings.Read(_values.GetValueOrDefault));

        Assert.Equal("TSUMMARY_CLAUDE_EFFORT must be one of: low, medium, high, xhigh, max.", error.Message);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.5")]
    public void Max_tokens_must_be_a_positive_whole_number(string maxTokens)
    {
        _values[ClaudeSettings.MaxTokensVariable] = maxTokens;

        var error = Assert.Throws<TaskSummaryException>(() => ClaudeSettings.Read(_values.GetValueOrDefault));

        Assert.Equal("TSUMMARY_CLAUDE_MAX_TOKENS must be a positive whole number.", error.Message);
    }

    [Fact]
    public async Task The_request_uses_the_configured_model_effort_and_max_tokens()
    {
        var anthropic = new FakeAnthropicApi();
        anthropic.AnswerWithTextBlocks("ok");

        await ClaudeClient.Connect("fake-ai-settings", ClaudeSettings.Read(_values.GetValueOrDefault), anthropic).AskAsync("Say hello", CancellationToken.None);

        var body = Assert.Single(anthropic.Requests).Body;
        Assert.Equal("claude-opus-5-5", body.GetProperty("model").GetString());
        Assert.Equal("xhigh", body.GetProperty("output_config").GetProperty("effort").GetString());
        Assert.Equal(32000, body.GetProperty("max_tokens").GetInt64());
    }

    [Fact]
    public async Task An_unknown_model_names_the_model_and_its_variable()
    {
        var anthropic = new FakeAnthropicApi();
        anthropic.AnswerWithStatus(404);

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() =>
            ClaudeClient.Connect("fake-ai-settings", ClaudeSettings.Read(_values.GetValueOrDefault), anthropic).AskAsync("Say hello", CancellationToken.None));

        Assert.Equal("Claude does not know the model \"claude-opus-5-5\". Check TSUMMARY_CLAUDE_MODEL.", error.Message);
    }

    [Fact]
    public async Task A_request_rejected_by_claude_points_to_the_settings()
    {
        var anthropic = new FakeAnthropicApi();
        anthropic.AnswerWithStatus(400);

        var error = await Assert.ThrowsAsync<TaskSummaryException>(() =>
            ClaudeClient.Connect("fake-ai-settings", ClaudeSettings.Read(_values.GetValueOrDefault), anthropic).AskAsync("Say hello", CancellationToken.None));

        Assert.Equal("Claude rejected the request. Check TSUMMARY_CLAUDE_MODEL, TSUMMARY_CLAUDE_EFFORT and TSUMMARY_CLAUDE_MAX_TOKENS.", error.Message);
    }

    public void Dispose() => File.Delete(_dotEnvPath);
}
