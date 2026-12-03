using Sprint3.Models;

namespace Sprint3.Repositories.Interface;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorNomeAsync(string nomeUsuario);
    Task AdicionarAsync(Usuario usuario);
}
