namespace TaskSummary.Cli.Configuration;

public enum TokenKind
{
    GitHub,
    Ai,
}

public static class TokenKindExtensions
{
    public static string Label(this TokenKind kind) => kind switch
    {
        TokenKind.GitHub => "GitHub token",
        TokenKind.Ai => "AI token (Anthropic)",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static UserConfig WithValue(this TokenKind kind, UserConfig config, string? value) => kind switch
    {
        TokenKind.GitHub => config with { GitHubToken = value },
        TokenKind.Ai => config with { AnthropicApiKey = value },
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };
}
