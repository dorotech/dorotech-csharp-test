using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Livraria.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher<Usuario> passwordHasher,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);

        // Mesma mensagem para e-mail inexistente e senha errada,
        // para não revelar quais e-mails estão cadastrados.
        if (usuario is null)
        {
            _logger.LogWarning("Login recusado: e-mail {Email} não cadastrado.", email);
            throw new CredenciaisInvalidasException();
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.Senha);
        if (resultado == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login recusado: senha incorreta para {Email}.", email);
            throw new CredenciaisInvalidasException();
        }

        _logger.LogInformation("Login do usuário {Email} feito com sucesso.", email);
        return _tokenService.GerarToken(usuario);
    }
}
