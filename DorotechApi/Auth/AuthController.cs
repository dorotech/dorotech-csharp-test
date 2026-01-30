using dorotech_csharp_test.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace dorotech_csharp_test.DorotechApi.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        
        if (dto.Usuario == "admin" && dto.Senha == "123")
        {
            var token = _tokenService.GenerateToken("Admin");
            return Ok(new { token });
        }

        return Unauthorized();
    }
}