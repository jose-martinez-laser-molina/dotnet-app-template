namespace MyApp;

internal sealed class FirebirdSettings
{
    public required string DataSource { get; init; }

    public required string Database { get; init; }

    public required string User { get; init; }

    public required string Password { get; init; }
}
