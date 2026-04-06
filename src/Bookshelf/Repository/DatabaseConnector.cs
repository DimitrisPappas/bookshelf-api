using Npgsql;

namespace Bookshelf.Repository;

public class DatabaseConnector
{
    private NpgsqlDataSourceBuilder _dataSourceBuilder;
    public NpgsqlDataSource DataSource { get; private set; }

    public DatabaseConnector(IConfiguration configuration)
    {
        _dataSourceBuilder = new NpgsqlDataSourceBuilder(GetConnectionString());
        DataSource = _dataSourceBuilder.Build();
    }

    /// <summary>
    /// Gets the connection string from .env.
    /// </summary>
    /// <returns>The connection string.</returns>
    /// <exception cref="NullReferenceException">Thrown when the connection string is not found.</exception>
    private string GetConnectionString()
    {
        return Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
               ?? throw new NullReferenceException("Connection string 'postgres' not found.");
    }
}