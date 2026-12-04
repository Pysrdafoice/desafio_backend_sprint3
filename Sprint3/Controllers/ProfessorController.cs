using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class ProfessorController : ControllerBase
{
    private readonly IProfessorService _professorService;

    public ProfessorController(IProfessorService professorService)
    {
        _professorService = professorService;
    }
    [Authorize]
    [HttpGet("BuscarProfessores")]
    public async Task<IActionResult> BuscarProfessores()
    {
        return Ok(await _professorService.BuscarProfessores());
    }
    [Authorize]
    [HttpPost("AdicionarProfessor")]
    public async Task<IActionResult> Adicionar(ProfessorDto professorDto)
    {
        try
        {
            await _professorService.Adicionar(professorDto);
            return Ok("Professor adicionado com sucesso.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize]
    [HttpDelete("ExcluirProfessor/{matriculaProfessor}")]
    public async Task<IActionResult> ExcluirProfessor(int matriculaProfessor)
    {
        try
        {
            await _professorService.ExcluirProfessor(matriculaProfessor);
            return Ok("Professor excluído com sucesso.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


}
