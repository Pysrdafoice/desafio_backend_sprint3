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
            await _authService.CadastrarAsync(dto);
            return Ok(new { mensagem = "Usauario cadastrado com sucesso" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UsuarioDto dto)
    {
        try
        {
            var token = await _authService.LoginAsync(dto);
            return Ok(new { token, usuario = dto.NomeUsuario });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { erro = ex.Message });
        }
    }
}
