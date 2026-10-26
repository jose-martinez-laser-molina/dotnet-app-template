using System.Text.Json;

namespace MyApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        AppSettings? settings = LoadSettings();
        if (settings is null)
        {
            return;
        }

        // Composition root: the only place that creates the adapters and connects them to the use cases.
        // The repositories receive the database, the use cases receive the repositories, and the
        // forms receive the use cases. Nothing uses the database yet: when you add the first
        // repository, keep it in a variable instead of discarding it.
        _ = new FirebirdDatabase(settings.Firebird);

        using var window = new MainWindow();
        Application.Run(window);
    }

    private static AppSettings? LoadSettings()
    {
        try
        {
            return AppSettings.Load();
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            _ = MessageBox.Show(
                Strings.SettingsErrorMessage,
                Strings.SettingsErrorCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            return null;
        }
    }
}
