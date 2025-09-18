using Dapper;
using PruebaSD.Application.Interfaces;
using PruebaSD.Domain.Entities;
using PruebaSD.Infrastructure.Data.Abstractions;

namespace PruebaSD.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDbConnectionFactory _factory;

    public UsuarioRepository(IDbConnectionFactory factory)
        => _factory = factory;

    public async Task<IEnumerable<Usuario>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT Id, Nombre, Apellido, Correo FROM dbo.Usuario";
        using var conn = _factory.CreateConnection();
        var result = await conn.QueryAsync<Usuario>(new CommandDefinition(sql, cancellationToken: ct));
        return result;
    }
}
