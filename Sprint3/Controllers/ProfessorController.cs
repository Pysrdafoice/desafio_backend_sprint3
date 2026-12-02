using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers;

public class ProfessorController : ControllerBase
{
    private readonly IProfessorService _professorService;

    public ProfessorController(IProfessorService professorService)
    {
        _professorService = professorService;
    }

    [HttpGet("BuscarProfessores")]
    public async Task<IActionResult> BuscarProfessores()
    {
        return Ok(await _professorService.BuscarProfessores());
    }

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
