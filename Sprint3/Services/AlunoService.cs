using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _alunoRepository;

    public AlunoService(IAlunoRepository alunoRepository)
    {
        _alunoRepository = alunoRepository;
    }

    public async Task Adicionar(AlunoDto alunodto)
    {
        var aluno = new Aluno
        {
            MatriculaAluno = alunodto.MatriculaAluno,
            CPF = alunodto.pessoa,
        };
        await _alunoRepository.Adicionar(aluno);
    }

    public async Task ExcluirAluno(int matriculaAlunodto)
    {
        await _alunoRepository.ExcluirAluno(matriculaAlunodto);
    }

    public async Task<Aluno> BuscarAlunoPorMatricula(int matriculaAlunodto)
    {
        return await _alunoRepository.BuscarAlunoPorMatricula(matriculaAlunodto);
    }

    public async Task<List<Aluno>> BuscarAlunos()
    {

        return await _alunoRepository.BuscarAlunos();
    }





}
