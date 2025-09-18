using PruebaSD.Domain.Entities;

namespace PruebaSD.Application.Interfaces;

public interface IUsuarioService
{
    Task<IEnumerable<Usuario>> ObtenerUsuariosAsync(CancellationToken ct = default);
}
