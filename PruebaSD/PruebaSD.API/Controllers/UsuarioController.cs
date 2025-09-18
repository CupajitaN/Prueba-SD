using Microsoft.AspNetCore.Mvc;
using PruebaSD.API.DTOs;
using PruebaSD.Application.Interfaces;

namespace PruebaSD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuarioController(IUsuarioService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var usuarios = await _service.ObtenerUsuariosAsync(ct);
        var dto = usuarios.Select(u => new UsuarioDto
        {
            Id = u.Id,
            Nombre = u.Nombre,
            Apellido = u.Apellido,
            Correo = u.Correo
        });

        return Ok(dto);
    }
}
