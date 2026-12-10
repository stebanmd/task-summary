using Spectre.Console.Testing;
using TaskSummary.Cli;
using TaskSummary.Cli.Configuration;

namespace TaskSummary.Specs.Support;

public sealed class CliDriver : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"tsummary-specs-{Guid.NewGuid():N}");

    private readonly Dictionary<string, string?> _originalEnvironment = [];

    private TextReader _standardInput = TextReader.Null;

    public CliDriver()
    {
        Store = new ConfigStore(Path.Combine(_root, "task-summary"), FakeEnvironment.GetValueOrDefault);
    }

    public TestConsole Console { get; } = new();

    public ConfigStore Store { get; }

    public Dictionary<string, string> FakeEnvironment { get; } = [];

    public FakeGitHub GitHub { get; } = new();

    public int ExitCode { get; private set; }

    public string Output => Console.Output;

    public void Run(params string[] args)
    {
        ExitCode = TaskSummaryApp.Create(Console, Store, _standardInput, GitHub.Connect).Run(args);
    }

    public void PipeIntoStandardInput(string text) => _standardInput = new StringReader(text + Environment.NewLine);

    public void MakeInteractive() => Console.Interactive();

    public void QueueTypedText(string text) => Console.Input.PushTextWithEnter(text);

    public void SetEnvironmentVariable(string name, string value)
    {
        _originalEnvironment.TryAdd(name, Environment.GetEnvironmentVariable(name));
        Environment.SetEnvironmentVariable(name, value);
    }

    public void Dispose()
    {
        foreach (var (name, value) in _originalEnvironment)
        {
            Environment.SetEnvironmentVariable(name, value);
        }

        Console.Dispose();
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
