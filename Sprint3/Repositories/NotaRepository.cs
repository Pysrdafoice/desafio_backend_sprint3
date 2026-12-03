using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Repositories;

public class NotaRepository : INotaRepository
{
    private readonly AppDbContext _context;

    public NotaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Nota nota)
    {
        _context.Notas.Add(nota);
        await _context.SaveChangesAsync();
    }

    public async Task<Nota> BuscarNotaPorId(int idNota)
    {
        var nota = await _context.Notas.FindAsync(idNota);
        return nota;
    }

    public async Task<List<Nota>> BuscarNotas()
    {
        return await _context.Notas.ToListAsync();
    }

    public async Task<List<Nota>> BuscarNotasPorAluno(Aluno matriculaAluno)
    {
        return await _context.Notas
            .Where(n => n.MatriculaAluno == matriculaAluno)
            .ToListAsync();
    }
    public async Task<List<Nota>> BuscarNotasPorMateria(Materias materia)
    {
        return await _context.Notas
            .Where(n => n.Materia == materia)
            .ToListAsync();
    }
    public async Task<List<Nota>> BuscarNotasPorUnidade(int unidade)
    {
        return await _context.Notas
            .Where(n => n.Unidade == unidade)
            .ToListAsync();
    }

    public async Task AtualizarNota(Nota nota)
    {
        _context.Notas.Update(nota);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirNota(int idNota)
    {
        var nota = await _context.Notas.FindAsync(idNota);
        if (nota != null)
        {
            _context.Notas.Remove(nota);
            await _context.SaveChangesAsync();
        }
    }



}
