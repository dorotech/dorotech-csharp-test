using Bookstore.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

/// <summary>Login do administrador.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    /// <summary>Faz login e devolve um token JWT.</summary>
    /// <param name="request">E-mail e senha.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="200">Login aceito.</response>
    /// <response code="400">E-mail ou senha não informados ou em formato inválido.</response>
    /// <response code="401">E-mail ou senha incorretos.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
        => await service.LoginAsync(request, cancellationToken);
}
