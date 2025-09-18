using PruebaSD.Application.Interfaces;
using PruebaSD.Domain.Entities;

namespace PruebaSD.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repo;

    public UsuarioService(IUsuarioRepository repo)
        => _repo = repo;

    public async Task<IEnumerable<Usuario>> ObtenerUsuariosAsync(CancellationToken ct = default)
    {
        var data = await _repo.GetAllAsync(ct);
        return data
            .OrderBy(u => u.Apellido)
            .ThenBy(u => u.Nombre);
    }
}
