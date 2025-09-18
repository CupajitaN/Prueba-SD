using System.Data;

namespace PruebaSD.Infrastructure.Data.Abstractions;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
