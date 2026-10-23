using FirebirdSql.Data.FirebirdClient;

namespace MyApp;

#pragma warning disable CA1812, MA0182 // Desactiva avisos, borrar después
internal sealed class FirebirdDatabase
{
    private readonly string _connectionString;

    public FirebirdDatabase()
    {
        var connectionStringBuilder = new FbConnectionStringBuilder
        {
            DataSource = "localhost",
            Database = @"C:\Datos\EMPRESA.FDB",
            UserID = "SYSDBA",
            Password = "masterkey",
            Charset = "UTF8",
        };

        _connectionString = connectionStringBuilder.ConnectionString;
    }

    public async Task<string?> GetCustomerNameAsync(int customerId)
    {
        var connection = new FbConnection(_connectionString);
        await using (connection.ConfigureAwait(false))
        {
            await connection.OpenAsync().ConfigureAwait(false);

            var command = new FbCommand("SELECT NAME FROM CUSTOMERS WHERE ID = @id", connection);
            await using (command.ConfigureAwait(false))
            {
                _ = command.Parameters.Add("@id", customerId);

                object? customerName = await command.ExecuteScalarAsync().ConfigureAwait(false);
                return customerName as string;
            }
        }
    }
}
