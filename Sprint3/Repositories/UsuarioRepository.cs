using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> BuscarPorNomeAsync(string nomeUsuario)
    {
        return _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario);
    }

    public async Task AdicionarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
}
