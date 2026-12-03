using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Services;

public class ProfessorService : IProfessorService
{
    private readonly IProfessorRepository _professorRepository;

    public ProfessorService(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }

    public async Task Adicionar(ProfessorDto professorDto)
    {
        var professor = new Professor
        {
            MatriculaProfessor = professorDto.MatriculaProfessor,
            Salario = professorDto.Salario,
            CPF = professorDto.CPF,
        };
        await _professorRepository.Adicionar(professor);
    }

    public async Task ExcluirProfessor(int matriculaProfessordto)
    {
        await _professorRepository.ExcluirProfessor(matriculaProfessordto);
    }

    public async Task<Professor> BuscarProfessorPorMatricula(int matriculaProfessordto  )
    {
        return await _professorRepository.BuscarProfessorPorMatricula(matriculaProfessordto);
    }

    public async Task<List<Professor>> BuscarProfessores()
    {

        return await _professorRepository.BuscarProfessores();
    }





}
