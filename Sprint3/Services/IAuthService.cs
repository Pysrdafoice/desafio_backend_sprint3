using Sprint3.Models;

namespace Sprint3.Services;

public interface IAuthService
{
    Task<Usuario> CadastrarAsync(string nomeUsuario, string senha);
    Task<string> LoginAsync(string nomeUsuario, string senha);
}
