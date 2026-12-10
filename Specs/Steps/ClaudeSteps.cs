using Reqnroll;
using TaskSummary.Cli;
using TaskSummary.Cli.Claude;
using TaskSummary.Cli.Configuration;
using TaskSummary.Specs.Support;

namespace TaskSummary.Specs.Steps;

[Binding]
public sealed class ClaudeSteps(CliDriver cli)
{
    private readonly FakeAnthropicApi _anthropic = new();

    private string? _reply;

    private TaskSummaryException? _error;

    [Given("no AI token is saved")]
    public void GivenNoAiTokenIsSaved() => Assert.Null(cli.Store.Load().AnthropicApiKey);

    [Given("the fake Anthropic API answers {string}")]
    public void GivenTheFakeAnthropicApiAnswers(string text)
    {
        EnsureAnAiTokenIsSaved();
        _anthropic.AnswerWithTextBlocks(text);
    }

    [Given("the fake Anthropic API answers with two text blocks, {string} and {string}")]
    public void GivenTheFakeAnthropicApiAnswersWithTwoTextBlocks(string first, string second)
    {
        EnsureAnAiTokenIsSaved();
        _anthropic.AnswerWithTextBlocks(first, second);
    }

    [Given("the fake Anthropic API answers {int}")]
    [Given("the fake Anthropic API answers {int} on every attempt")]
    public void GivenTheFakeAnthropicApiAnswersStatus(int status)
    {
        EnsureAnAiTokenIsSaved();
        _anthropic.AnswerWithStatus(status);
    }

    [When("I send {string}")]
    public async Task WhenISend(string prompt)
    {
        try
        {
            _reply = await ClaudeClient.Connect(cli.Store.Token(TokenKind.Ai, cli.Store.Load()), ClaudeSettings.Load(cli.Store), _anthropic)
                .AskAsync(prompt, CancellationToken.None);
        }
        catch (TaskSummaryException error)
        {
            _error = error;
        }
    }

    [Then("the reply is {string}")]
    public void ThenTheReplyIs(string reply)
    {
        Assert.Null(_error);
        Assert.Equal(reply, _reply);
    }

    [Then("the request used the model {string}, the key {string} and the prompt {string}")]
    public void ThenTheRequestUsed(string model, string key, string prompt)
    {
        var request = Assert.Single(_anthropic.Requests);
        Assert.Equal(model, request.Body.GetProperty("model").GetString());
        Assert.Equal($"Bearer {key}", request.Headers["Authorization"]);
        var message = Assert.Single(request.Body.GetProperty("messages").EnumerateArray());
        Assert.Equal("user", message.GetProperty("role").GetString());
        Assert.Equal(prompt, message.GetProperty("content").GetString());
    }

    [Then("the request used the model {string}, the effort {string} and max tokens {long}")]
    public void ThenTheRequestUsedTheSettings(string model, string effort, long maxTokens)
    {
        var body = Assert.Single(_anthropic.Requests).Body;
        Assert.Equal(model, body.GetProperty("model").GetString());
        Assert.Equal(effort, body.GetProperty("output_config").GetProperty("effort").GetString());
        Assert.Equal(maxTokens, body.GetProperty("max_tokens").GetInt64());
    }

    [Then("the request asked for the server-side fallback {string}")]
    public void ThenTheRequestAskedForTheServerSideFallback(string fallback)
    {
        var request = Assert.Single(_anthropic.Requests);
        Assert.Equal(fallback, request.Body.GetProperty("fallbacks").GetString());
    }

    [Then("the error is {string}")]
    public void ThenTheErrorIs(string message) => Assert.Equal(message, _error?.Message);

    [Then("the error does not contain {string}")]
    public void ThenTheErrorDoesNotContain(string text) => Assert.DoesNotContain(text, _error!.Message);

    [Then("no request reaches the Anthropic API")]
    public void ThenNoRequestReachesTheAnthropicApi() => Assert.Empty(_anthropic.Requests);

    private void EnsureAnAiTokenIsSaved()
    {
        if (string.IsNullOrEmpty(cli.Store.Load().AnthropicApiKey))
        {
            cli.Store.Save(cli.Store.Load() with { AnthropicApiKey = "fake-ai-claude" });
        }
    }
}
