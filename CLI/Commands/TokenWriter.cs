using Spectre.Console;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Cli.Commands;

public sealed class TokenWriter(IAnsiConsole console, ConfigStore store)
{
    public int Save(TokenKind kind, string token)
    {
        var trimmed = token.Trim();
        if (trimmed.Length == 0)
        {
            console.MarkupLine("[red]Token cannot be empty.[/]");
            return 1;
        }

        store.Save(kind.WithValue(store.Load(), trimmed));
        console.MarkupLineInterpolated($"[green]{kind.Label()} saved[/] to {store.FilePath}");
        return 0;
    }
}
