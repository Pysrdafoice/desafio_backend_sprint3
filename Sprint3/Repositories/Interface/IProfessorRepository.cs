using Sprint3.Models;

namespace Sprint3.Repositories.Interface;

public interface IProfessorRepository
{
    Task Adicionar(Professor professor);

    Task ExcluirProfessor(int matriculaProfessor);

    Task<Professor> BuscarProfessorPorMatricula(int matriculaProfessor);

    Task<List<Professor>> BuscarProfessores();


}
