using Bookstore.Domain.Entities;

namespace Bookstore.Application.Abstractions;

/// <summary>Gera o token de acesso de um usuário.</summary>
public interface ITokenService
{
    AccessToken Generate(User user);
}

/// <summary>Token gerado e o momento em que deixa de valer.</summary>
public record AccessToken(string Value, DateTimeOffset ExpiresAt);
