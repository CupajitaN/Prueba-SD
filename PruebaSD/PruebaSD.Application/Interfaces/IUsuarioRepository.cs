using PruebaSD.Domain.Entities;

namespace PruebaSD.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuario>> GetAllAsync(CancellationToken ct = default);
}
