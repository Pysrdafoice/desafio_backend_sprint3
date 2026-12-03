using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Repositories;

public class SalaRepository : ISalaRepository
{
    private readonly AppDbContext _context;

    public SalaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Sala sala)
    {
        _context.Salas.Add(sala);
        await _context.SaveChangesAsync();
    }

    public async Task<Sala> BuscarSalaPorId(int idSala)
    {
        var sala = await _context.Salas.FindAsync(idSala);
        return sala;
    }

    public async Task<List<Sala>> BuscarSalas()
    {
        return await _context.Salas.ToListAsync();
    }

    
    public async Task AtualizarSala(Sala sala)
    {
        _context.Salas.Update(sala);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirSala(int idSala)
    {
        var sala = await _context.Salas.FindAsync(idSala);
        if (sala != null)
        {
            _context.Salas.Remove(sala);
            await _context.SaveChangesAsync();
        }
    }



}
