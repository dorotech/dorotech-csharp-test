using Livraria.Api.DTOs;
using Livraria.Api.Models;

namespace Livraria.Api.Services;

public interface ITokenService
{
    LoginResponse GerarToken(Usuario usuario);
}
