using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Repositories;

public class AlunoRepository : IAlunoRepository
{
    private readonly AppDbContext _context;

    public AlunoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Aluno aluno)
    {
        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirAluno(int matriculaAluno)
    {
        var aluno = await _context.Alunos.FindAsync(matriculaAluno);
        if (aluno != null)
        {
            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Aluno>> BuscarAlunos()
    {
        return await _context.Alunos.ToListAsync();
    }

    public async Task<Aluno> BuscarAlunoPorMatricula(int matriculaAluno)
    {
        var aluno = await _context.Alunos.FindAsync(matriculaAluno);
        return aluno;
    }


}
