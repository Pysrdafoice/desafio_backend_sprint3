using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface IProfessorService
{
    Task Adicionar(ProfessorDto professorDto);
    Task ExcluirProfessor(int matriculaProfessor);
    Task<Professor> BuscarProfessorPorMatricula(int matriculaProfessor);
    Task<List<Professor>> BuscarProfessores();
}
