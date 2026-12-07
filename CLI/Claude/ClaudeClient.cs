using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace TaskSummary.Cli.Claude;

public sealed class ClaudeClient(AnthropicClient anthropic, ClaudeSettings settings) : IClaudeClient
{
    private const string ServerSideFallbackBeta = "server-side-fallback-2026-07-01";

    public static ClaudeClient Connect(string? apiKey, ClaudeSettings settings, HttpMessageHandler? handler = null)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            throw TaskSummaryException.AiTokenNotSet();
        }

        return new ClaudeClient(
            new AnthropicClient
            {
                ApiKey = apiKey,
                HttpClient = new HttpClient(handler ?? new SocketsHttpHandler()) { Timeout = Timeout.InfiniteTimeSpan },
            },
            settings);
    }

    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken)
    {
        var reply = await SendAsync(prompt, cancellationToken);
        if (reply.StopReason == BetaStopReason.Refusal)
        {
            throw TaskSummaryException.ClaudeDeclined();
        }

        return string.Concat(reply.Content.Select(block => block.Value).OfType<BetaTextBlock>().Select(text => text.Text));
    }

    private async Task<BetaMessage> SendAsync(string prompt, CancellationToken cancellationToken)
    {
        try
        {
            return await anthropic.Beta.Messages.Create(
                new MessageCreateParams
                {
                    Model = settings.Model,
                    MaxTokens = settings.MaxTokens,
                    OutputConfig = new BetaOutputConfig { Effort = settings.Effort },
                    Messages = [new BetaUserMessageParam { Content = prompt }],
                    Betas = [ServerSideFallbackBeta],
                    Fallbacks = new Default(),
                },
                cancellationToken);
        }
        catch (AnthropicUnauthorizedException)
        {
            throw TaskSummaryException.InvalidAiToken();
        }
        catch (AnthropicNotFoundException)
        {
            throw TaskSummaryException.UnknownClaudeModel(settings.Model);
        }
        catch (AnthropicBadRequestException)
        {
            throw TaskSummaryException.ClaudeRejectedSettings();
        }
        catch (Exception error) when (error is AnthropicRateLimitException or Anthropic5xxException)
        {
            throw TaskSummaryException.ClaudeUnavailable();
        }
        catch (AnthropicIOException)
        {
            throw TaskSummaryException.ClaudeUnreachable();
        }
    }
}
