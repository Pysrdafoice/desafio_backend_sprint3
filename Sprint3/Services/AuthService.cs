using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Sprint3.DTOs;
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

    public async Task<Usuario> CadastrarAsync(UsuarioDto dto)
    {
        var nomeUsuario = dto.NomeUsuario.Trim();
        var senha = dto.Senha;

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

    public async Task<string> LoginAsync(UsuarioDto dto)
    {
        var usuario = await _usuarioRepository.BuscarPorNomeAsync(dto.NomeUsuario.Trim());
        if (usuario is null)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha);
        if (resultado == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NomeUsuario),
            }),

            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key)
            , SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: tokenDescriptor.Subject.Claims,
            expires: tokenDescriptor.Expires,
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
