using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Sprint3.Models;
using Sprint3.Repositories.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Sprint3.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
    }

    public async Task<Usuario> CadastrarAsync(string nomeUsuario, string senha)
    {
        nomeUsuario = nomeUsuario.Trim();
        if (string.IsNullOrWhiteSpace(nomeUsuario) || string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("Informe o nome de usuário e a senha.");

        if (senha.Length < 6)
            throw new ArgumentException("A senha deve possuir pelo menos 6 caracteres.");

        if (await _usuarioRepository.BuscarPorNomeAsync(nomeUsuario) is not null)
            throw new InvalidOperationException("Este nome de usuário já está cadastrado.");

        var usuario = new Usuario { NomeUsuario = nomeUsuario };
        usuario.Senha = _passwordHasher.HashPassword(usuario, senha);
        await _usuarioRepository.AdicionarAsync(usuario);
        return usuario;
    }

    public async Task<string> LoginAsync(string nomeUsuario, string senha)
    {
        var usuario = await _usuarioRepository.BuscarPorNomeAsync(nomeUsuario.Trim());
        if (usuario is null)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, senha);
        if (resultado == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        var jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("A chave Jwt:Key não foi configurada.");

        var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException("Jwt:Key deve possuir pelo menos 32 bytes para HS256.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NomeUsuario)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
