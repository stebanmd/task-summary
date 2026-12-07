namespace TaskSummary.Cli.Claude;

public static class DotEnv
{
    public static Dictionary<string, string> Read(string path) => File.Exists(path) ? Parse(File.ReadLines(path)) : [];

    public static Dictionary<string, string> ReadDefaults()
    {
        using var stream = typeof(DotEnv).Assembly.GetManifestResourceStream("defaults.env")
            ?? throw new InvalidOperationException("The default settings are not embedded in the tool.");
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd().Split('\n'));
    }

    private static Dictionary<string, string> Parse(IEnumerable<string> lines) =>
        lines
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#') && line.Contains('='))
            .Select(line => line.StartsWith("export ") ? line["export ".Length..] : line)
            .Select(line => line.Split('=', 2))
            .GroupBy(pair => pair[0].Trim())
            .ToDictionary(group => group.Key, group => group.Last()[1].Trim().Trim('"'));
}
