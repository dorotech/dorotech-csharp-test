using System.ComponentModel.DataAnnotations;
using Bookstore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

/// <summary>Credenciais de autenticação do administrador.</summary>
public record LoginRequest(
    [Required] string Username,
    [Required] string Password
);

/// <summary>Token JWT retornado após autenticação bem-sucedida.</summary>
public record LoginResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAt,
    string Role
);

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    ITokenService tokenService,
    IConfiguration configuration,
    ILogger<AuthController> logger) : ControllerBase
{
    /// <summary>Autentica o administrador e retorna um token JWT Bearer para uso no Swagger.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var expectedUser = configuration["AdminCredentials:Username"] ?? "admin";
        var expectedPass = configuration["AdminCredentials:Password"] ?? "DoroTech@2026";

        if (request.Username != expectedUser || request.Password != expectedPass)
        {
            logger.LogWarning("Tentativa de login inválida para o usuário {Username}", request.Username);
            return Unauthorized(new { message = "Usuário ou senha inválidos." });
        }

        var (token, expiresAt) = tokenService.GenerateAdminToken(request.Username);
        logger.LogInformation("Token JWT emitido para o administrador {Username}", request.Username);

        return Ok(new LoginResponse(token, "Bearer", expiresAt, "Admin"));
    }
}
