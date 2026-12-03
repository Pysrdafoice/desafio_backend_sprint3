using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Repositories;

public class ProfessorRepository : IProfessorRepository
{
    private readonly AppDbContext _context;

    public ProfessorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Professor professor)
    {
        _context.Professores.Add(professor);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirProfessor(int matriculaProfessor)
    {
        var professor = await _context.Professores.FindAsync(matriculaProfessor);
        if (professor != null)
        {
            _context.Professores.Remove(professor);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Professor>> BuscarProfessores()
    {
        return await _context.Professores.ToListAsync();
    }

    public async Task<Professor> BuscarProfessorPorMatricula(int matriculaProfessor)
    {
        var professor = await _context.Professores.FindAsync(matriculaProfessor);
        return professor;
    }


}
