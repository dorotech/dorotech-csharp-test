using Livraria.Api.DTOs;
using Livraria.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Api.Controllers;

/// <summary>
/// Autenticação do administrador.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Faz login e devolve um token JWT válido por 60 minutos.
    /// </summary>
    /// <remarks>
    /// Copie o valor de "token" da resposta, clique em "Authorize" no topo da página
    /// e cole o token (sem a palavra "Bearer").
    /// </remarks>
    /// <param name="request">E-mail e senha.</param>
    /// <returns>O token e a data de expiração.</returns>
    /// <response code="200">Login feito com sucesso.</response>
    /// <response code="400">E-mail ou senha não informados.</response>
    /// <response code="401">E-mail ou senha inválidos.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var resposta = await _authService.LoginAsync(request);
        return Ok(resposta);
    }
}
