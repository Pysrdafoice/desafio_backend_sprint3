using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface IAlunoService
{

    Task<List<Aluno>> BuscarAlunos();
    Task Adicionar(AlunoDto alunodto);
    Task ExcluirAluno(int matriculaAlunodto);
    Task<Aluno> BuscarAlunoPorMatricula(int matriculaAlunodto);

}
