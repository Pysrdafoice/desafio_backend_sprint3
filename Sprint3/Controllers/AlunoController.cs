using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class AlunoController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }
    [Authorize]
    [HttpGet("BuscarAlunos")]

    public async Task<IActionResult> BuscarAlunos()
    {
        return Ok(await _alunoService.BuscarAlunos());
    }
    [Authorize]
    [HttpGet("BuscarAlunoPorMatricula/{matriculaAlunodto}")]
    public async Task<IActionResult> BuscarAlunoPorMatricula(int matriculaAlunodto)
    {
        var aluno = await _alunoService.BuscarAlunoPorMatricula(matriculaAlunodto);
        if (aluno == null)
        {
            return NotFound("Aluno não encontrado.");
        }
        return Ok(aluno);
    }
    [Authorize]
    [HttpPost("AdicionarAluno")]

    public async Task<IActionResult> Adicionar(AlunoDto alunodto)
    {
        try
        {
            await _alunoService.Adicionar(alunodto);
            return Ok("Aluno adicionado com sucesso.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

    }

    [Authorize]
    [HttpDelete("ExcluirAluno/{matriculaAlunodto}")]


        public async Task<IActionResult> ExcluirAluno(int matriculaAlunodto)
    {
        try
        {
            await _alunoService.ExcluirAluno(matriculaAlunodto);
            return Ok("Aluno excluído com sucesso.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}


