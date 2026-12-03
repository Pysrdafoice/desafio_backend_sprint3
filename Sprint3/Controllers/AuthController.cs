using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar([FromBody] UsuarioDto dto)
    {
        try
        {
            var usuario = await _authService.CadastrarAsync(dto.NomeUsuario, dto.Senha);
            return CreatedAtAction(nameof(Cadastrar), new { id = usuario.Id },
                new { mensagem = "Usuário cadastrado com sucesso.", usuario = usuario.NomeUsuario });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UsuarioDto dto)
    {
        try
        {
            var token = await _authService.LoginAsync(dto.NomeUsuario, dto.Senha);
            return Ok(new { token, tipo = "Bearer", usuario = dto.NomeUsuario });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { erro = ex.Message });
        }
    }
}
