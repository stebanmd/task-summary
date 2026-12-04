namespace TaskSummary.Cli;

public static class HelpDocs
{
    public static string Read(string name = "index")
    {
        using var stream = typeof(HelpDocs).Assembly.GetManifestResourceStream($"help/{name}.md")
            ?? throw new InvalidOperationException($"Help document '{name}' is not embedded in the tool.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
