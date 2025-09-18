using System.Data;
using Microsoft.Data.SqlClient;
using PruebaSD.Infrastructure.Data.Abstractions;

namespace PruebaSD.Infrastructure.Data;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
        => _connectionString = connectionString;

    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);
}
