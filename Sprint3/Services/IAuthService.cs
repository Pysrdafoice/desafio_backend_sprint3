using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface IAuthService
{
    Task<Usuario> CadastrarAsync(UsuarioDto dto);
    Task<string> LoginAsync(UsuarioDto dto);
}
