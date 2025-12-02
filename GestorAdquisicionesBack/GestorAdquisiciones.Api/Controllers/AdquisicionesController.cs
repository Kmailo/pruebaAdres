using GestorAdquisiciones.Application.Gestor.Commands;
using GestorAdquisiciones.Application.Gestor.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestorAdquisiciones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdquisicionesController(IMediator _mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearAdquisicionCommand comando)
    {
        var id = await _mediator.Send(comando);
        return CreatedAtAction(nameof(ObtenerHistorial), new { id }, new { id, mensaje = "Creado exitosamente" });
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] ObtenerAdquisicionesQuery consulta)
    {
        var resultado = await _mediator.Send(consulta);
        return Ok(resultado);
    }

    [HttpGet("{id}/historial")]
    public async Task<IActionResult> ObtenerHistorial(string id)
    {
        var resultado = await _mediator.Send(new ObtenerHistorialQuery(id));
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Modificar(string id, [FromBody] ActualizarAdquisicionCommand comando)
    {
        var comandoConId = comando with { Id = id };
        var exito = await _mediator.Send(comandoConId);

        return exito ? NoContent() : NotFound();
    }

    [HttpPut("cambiar-estado/{id}")]
    public async Task<IActionResult> Desactivar(string id)
    {
        var exito = await _mediator.Send(new DesactivarAdquisicionCommand(id));
        return exito ? NoContent() : NotFound();
    }
}