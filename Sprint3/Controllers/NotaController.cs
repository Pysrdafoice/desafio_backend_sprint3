using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.Models;
using Sprint3.Services;

namespace Sprint3.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotaController : ControllerBase
{
    private readonly INotaService _notaService;

    public NotaController(INotaService notaService)
    {
        _notaService = notaService;
    }
    [Authorize]
    [HttpGet("BuscarNotas")]
    public async Task<IActionResult> BuscarNotas()
    {
        return Ok(await _notaService.BuscarNotas());
    }
    [Authorize]
    [HttpPost("AdicionarNota")]
    public async Task<IActionResult> AdicionarNota([FromBody] Nota nota)
    {
        await _notaService.Adicionar(nota);
        return CreatedAtAction(nameof(BuscarNotaPorId), new { idNota = nota.Id }, nota);
    }
    [Authorize]
    [HttpPut("AtualizarNota/{idNota}")]
    public async Task<IActionResult> AtualizarNota(int idNota, [FromBody] Nota nota)
    {
        if (idNota != nota.Id)
        {
            return BadRequest("O ID da nota não corresponde ao ID fornecido.");
        }
        await _notaService.AtualizarNota(nota);
        return NoContent();
    }
    [Authorize]
    [HttpDelete("ExcluirNota/{idNota}")]
    public async Task<IActionResult> ExcluirNota(int idNota)
    {
        await _notaService.ExcluirNota(idNota);
        return NoContent();
    }
    [Authorize]
    [HttpGet("BuscarNotaPorId/{idNota}")]
    
    public async Task<IActionResult> BuscarNotaPorId(int idNota)
    {
        var nota = await _notaService.BuscarNotaPorId(idNota);
        if (nota == null)
        {
            return NotFound();
        }
        return Ok(nota);
    }
}
