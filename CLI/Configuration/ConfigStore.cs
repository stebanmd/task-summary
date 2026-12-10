using System.Runtime.Versioning;
using System.Text.Json;

namespace TaskSummary.Cli.Configuration;

public sealed class ConfigStore(string directory, Func<string, string?>? readEnvironment = null)
{
    private const UnixFileMode OwnerOnlyFile = UnixFileMode.UserRead | UnixFileMode.UserWrite;
    private const UnixFileMode OwnerOnlyFolder = OwnerOnlyFile | UnixFileMode.UserExecute;

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly Func<string, string?> _readEnvironment = readEnvironment ?? Environment.GetEnvironmentVariable;

    public string FilePath { get; } = Path.Combine(directory, "config.json");

    public static ConfigStore ForCurrentUser()
    {
        if (OperatingSystem.IsWindows())
        {
            return new ConfigStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "task-summary"));
        }

        var xdgConfigHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        var configHome = Path.IsPathRooted(xdgConfigHome)
            ? xdgConfigHome
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
        return new ConfigStore(Path.Combine(configHome, "task-summary"));
    }

    public UserConfig Load()
    {
        if (!File.Exists(FilePath))
        {
            return new UserConfig();
        }

        try
        {
            return JsonSerializer.Deserialize<UserConfig>(File.ReadAllText(FilePath), _jsonOptions) ?? new UserConfig();
        }
        catch (JsonException)
        {
            throw new InvalidDataException($"The config file {FilePath} is not valid JSON. Fix it or delete it, then try again.");
        }
    }

    public string? EnvironmentValue(string variable) => NonBlank(_readEnvironment(variable));

    public string? EnvironmentToken(TokenKind kind) => EnvironmentValue(kind.EnvironmentVariable());

    public string? Token(TokenKind kind, UserConfig saved) => EnvironmentToken(kind) ?? kind.SavedValue(saved);

    public string ClaudeValue(ClaudeSetting setting, UserConfig saved) =>
        EnvironmentValue(setting.EnvironmentVariable) ?? NonBlank(setting.SavedValue(saved)) ?? setting.DefaultValue;

    public void Save(UserConfig config)
    {
        var json = JsonSerializer.Serialize(config, _jsonOptions);
        var temporaryPath = FilePath + ".tmp";
        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(temporaryPath, json);
        }
        else
        {
            WriteOwnerOnly(temporaryPath, json);
        }

        File.Move(temporaryPath, FilePath, overwrite: true);
    }

    public void Delete() => File.Delete(FilePath);

    private static string? NonBlank(string? value) => value?.Trim() is { Length: > 0 } trimmed ? trimmed : null;

    [UnsupportedOSPlatform("windows")]
    private void WriteOwnerOnly(string path, string json)
    {
        Directory.CreateDirectory(directory, OwnerOnlyFolder);
        File.SetUnixFileMode(directory, OwnerOnlyFolder);
        using var stream = new FileStream(path, new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write, UnixCreateMode = OwnerOnlyFile });
        File.SetUnixFileMode(stream.SafeFileHandle, OwnerOnlyFile);
        using var writer = new StreamWriter(stream);
        writer.Write(json);
    }
}
