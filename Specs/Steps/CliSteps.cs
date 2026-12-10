using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using Reqnroll;
using Reqnroll.UnitTestProvider;
using TaskSummary.Cli;
using TaskSummary.Cli.Configuration;
using TaskSummary.Specs.Support;

namespace TaskSummary.Specs.Steps;

[Binding]
public sealed partial class CliSteps(CliDriver cli, IUnitTestRuntimeProvider runtime)
{
    [BeforeScenario("unix")]
    public void SkipOnWindows()
    {
        if (OperatingSystem.IsWindows())
        {
            runtime.TestIgnore("Unix file modes only.");
        }
    }

    [Given("the terminal is interactive")]
    public void GivenTheTerminalIsInteractive() => cli.MakeInteractive();

    [Given("{string} is piped into tsummary")]
    public void GivenIsPipedIntoTsummary(string text) => cli.PipeIntoStandardInput(text);

    [Given("I will type {string}")]
    public void GivenIWillType(string text) => cli.QueueTypedText(text);

    [Given("the saved GitHub token is {string}")]
    public void GivenTheSavedGitHubTokenIs(string token) =>
        cli.Store.Save(cli.Store.Load() with { GitHubToken = token });

    [Given("the saved AI token is {string}")]
    public void GivenTheSavedAiTokenIs(string token) =>
        cli.Store.Save(cli.Store.Load() with { AnthropicApiKey = token });

    [Given("the saved Claude setting {string} is {string}")]
    public void GivenTheSavedClaudeSettingIs(string command, string value) =>
        cli.Store.Save(ClaudeSetting.Named(command).WithValue(cli.Store.Load(), value));

    [Given("the config file contains {string}")]
    public void GivenTheConfigFileContains(string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(cli.Store.FilePath)!);
        File.WriteAllText(cli.Store.FilePath, content);
    }

    [Given("the config file exists with mode {int}")]
    public void GivenTheConfigFileExistsWithMode(int octalMode)
    {
        GivenTheConfigFileContains("{}");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(cli.Store.FilePath, (UnixFileMode)Convert.ToInt32(octalMode.ToString(), 8));
        }
    }

    [Given("XDG_CONFIG_HOME is {string}")]
    public void GivenXdgConfigHomeIs(string path) => cli.SetEnvironmentVariable("XDG_CONFIG_HOME", path);

    [Given(@"^(TSUMMARY_\w+) is ""(.*)""$")]
    public void GivenTheTsummaryVariableIs(string name, string value) => cli.FakeEnvironment[name] = value;

    [When("I run {string}")]
    public void WhenIRun(string commandLine) =>
        cli.Run(commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray());

    [When(@"^I run tsummary with arguments (.+)$")]
    public void WhenIRunTsummaryWithArguments(string quotedArguments) =>
        cli.Run(QuotedValue().Matches(quotedArguments).Select(match => match.Groups[1].Value).ToArray());

    [Then("the exit code is {int}")]
    public void ThenTheExitCodeIs(int exitCode) => Assert.Equal(exitCode, cli.ExitCode);

    [Then("the output contains {string}")]
    public void ThenTheOutputContains(string text) => Assert.Contains(text, cli.Output);

    [Then("the output does not contain {string}")]
    public void ThenTheOutputDoesNotContain(string text) => Assert.DoesNotContain(text, cli.Output);

    [Then("the output is the tool version")]
    public void ThenTheOutputIsTheToolVersion() =>
        Assert.Equal(typeof(TaskSummaryApp).Assembly.GetName().Version!.ToString(3), cli.Output.Trim());

    [Then("the output contains the tool version")]
    public void ThenTheOutputContainsTheToolVersion() =>
        Assert.Contains(typeof(TaskSummaryApp).Assembly.GetName().Version!.ToString(3), cli.Output);

    [Then("the output shows {string} as {string}")]
    [Then("the status table shows {string} as {string}")]
    public void ThenTheOutputShowsAs(string setting, string status)
    {
        var row = cli.Output.Split('\n').LastOrDefault(line => line.Contains(setting));
        Assert.True(row is not null, $"No output line mentions '{setting}'.");
        var cells = row.Split('│', '|').Select(cell => cell.Trim()).Where(cell => cell.Length > 0).ToList();
        var settingCell = cells.FindIndex(cell => cell.Contains(setting));
        Assert.Equal(status, cells.ElementAtOrDefault(settingCell + 1));
    }

    [Then("the saved GitHub token is {string}")]
    public void ThenTheSavedGitHubTokenIs(string token) => Assert.Equal(token, cli.Store.Load().GitHubToken);

    [Then("the saved AI token is {string}")]
    public void ThenTheSavedAiTokenIs(string token) => Assert.Equal(token, cli.Store.Load().AnthropicApiKey);

    [Then("the saved Claude setting {string} is {string}")]
    public void ThenTheSavedClaudeSettingIs(string command, string value) =>
        Assert.Equal(value, ClaudeSetting.Named(command).SavedValue(cli.Store.Load()));

    [Then("no Claude setting {string} is saved")]
    public void ThenNoClaudeSettingIsSaved(string command) => Assert.Null(ClaudeSetting.Named(command).SavedValue(cli.Store.Load()));

    [Then("tokens are saved under {string}")]
    public void ThenTokensAreSavedUnder(string folder)
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var expected = Path.Combine(folder.Replace("~", home), "config.json");
        Assert.Equal(expected, ConfigStore.ForCurrentUser().FilePath);
    }

    [Then("no GitHub token is saved")]
    public void ThenNoGitHubTokenIsSaved() => Assert.Null(cli.Store.Load().GitHubToken);

    [Then("no AI token is saved")]
    public void ThenNoAiTokenIsSaved() => Assert.Null(cli.Store.Load().AnthropicApiKey);

    [Then("the config file still contains {string}")]
    public void ThenTheConfigFileStillContains(string content) =>
        Assert.Equal(content, File.ReadAllText(cli.Store.FilePath));

    [UnsupportedOSPlatform("windows")]
    [Then("the config file mode is {int}")]
    public void ThenTheConfigFileModeIs(int octalMode) =>
        Assert.Equal(octalMode.ToString(), OctalMode(File.GetUnixFileMode(cli.Store.FilePath)));

    [UnsupportedOSPlatform("windows")]
    [Then("the config folder mode is {int}")]
    public void ThenTheConfigFolderModeIs(int octalMode) =>
        Assert.Equal(octalMode.ToString(), OctalMode(File.GetUnixFileMode(Path.GetDirectoryName(cli.Store.FilePath)!)));

    [UnsupportedOSPlatform("windows")]
    private static string OctalMode(UnixFileMode mode) => Convert.ToString((int)mode, 8);

    [GeneratedRegex("\"([^\"]*)\"")]
    private static partial Regex QuotedValue();
}
