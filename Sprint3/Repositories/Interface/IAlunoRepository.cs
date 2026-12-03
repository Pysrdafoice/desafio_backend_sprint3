using Sprint3.Models;

namespace Sprint3.Repositories.Interface;

public interface IAlunoRepository
{
    Task Adicionar(Aluno aluno);

    Task ExcluirAluno(int matriculaAluno);

    Task<Aluno> BuscarAlunoPorMatricula(int matriculaAluno);

    Task<List<Aluno>> BuscarAlunos();


}
