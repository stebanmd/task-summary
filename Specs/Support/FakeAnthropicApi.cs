using System.Net;
using System.Text;
using System.Text.Json;

namespace TaskSummary.Specs.Support;

public sealed class FakeAnthropicApi : HttpMessageHandler
{
    private Func<HttpResponseMessage> _respond = () => new HttpResponseMessage(HttpStatusCode.NotImplemented);

    public List<SentRequest> Requests { get; } = [];

    public void AnswerWithTextBlocks(params string[] texts)
    {
        var content = texts.Select(text => new { type = "text", text });
        var body = JsonSerializer.Serialize(new
        {
            id = "msg_fake",
            type = "message",
            role = "assistant",
            model = "claude-sonnet-5-5",
            content,
            stop_reason = "end_turn",
            stop_sequence = (string?)null,
            usage = new { input_tokens = 1, output_tokens = 1 },
        });
        _respond = () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    public void AnswerWithStatus(int status) =>
        _respond = () => new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent("""{"type":"error","error":{"type":"api_error","message":"fake failure"}}""", Encoding.UTF8, "application/json"),
        };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new SentRequest(request.Headers.ToDictionary(header => header.Key, header => string.Join(",", header.Value), StringComparer.OrdinalIgnoreCase), JsonDocument.Parse(body).RootElement));
        return _respond();
    }

    public sealed record SentRequest(IReadOnlyDictionary<string, string> Headers, JsonElement Body);
}
