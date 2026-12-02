using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers;

public class AlunoController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }

    [HttpGet("BuscarAlunos")]

    public async Task<IActionResult> BuscarAlunos()
    {
        return Ok(await _alunoService.BuscarAlunos());
    }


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


