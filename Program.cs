using System.Text.Json;
using MyApp;

AppSettings? settings = LoadSettings();
if (settings is null)
{
    return 1;
}

// Composition root: the only place that creates the adapters and connects them to the use cases.
// The adapters receive their settings, and the use cases receive the adapters that implement
// their ports.
return 0;

static AppSettings? LoadSettings()
{
    try
    {
        return AppSettings.Load();
    }
    catch (Exception exception)
        when (exception is IOException or UnauthorizedAccessException or JsonException)
    {
        Console.Error.WriteLine(Strings.SettingsErrorMessage);

        return null;
    }
}
