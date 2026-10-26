using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyApp;

/// <summary>
/// The settings of every adapter, read from appsettings.json in the program folder. They hold
/// secrets such as passwords, so the file is not in the repository: each installation has its
/// own, and appsettings.example.json shows the format.
/// </summary>
internal sealed partial class AppSettings
{
    public required FirebirdSettings Firebird { get; init; }

    public static AppSettings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        string json = File.ReadAllText(path);

        // Throws JsonException if a required setting is missing
        AppSettings? settings = JsonSerializer.Deserialize(json, JsonContext.Default.AppSettings);

        return settings
            ?? throw new JsonException($"The file {path} does not contain any settings.");
    }

    /// <summary>
    /// Source generation creates the settings types in code instead of with reflection, so CA1812
    /// sees them used.
    /// </summary>
    [JsonSerializable(typeof(AppSettings))]
    private sealed partial class JsonContext : JsonSerializerContext;
}
