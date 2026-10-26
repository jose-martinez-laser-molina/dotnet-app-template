using FirebirdSql.Data.FirebirdClient;

namespace MyApp;

internal sealed class FirebirdDatabase
{
    private readonly string _connectionString;

    public FirebirdDatabase(FirebirdSettings settings)
    {
        var connectionStringBuilder = new FbConnectionStringBuilder
        {
            DataSource = settings.DataSource,
            Database = settings.Database,
            UserID = settings.User,
            Password = settings.Password,
            Charset = "UTF8",
        };

        _connectionString = connectionStringBuilder.ConnectionString;
    }

    public FbConnection CreateConnection()
    {
        return new FbConnection(_connectionString);
    }
}
