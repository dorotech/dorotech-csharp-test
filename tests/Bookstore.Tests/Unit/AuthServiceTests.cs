using Bookstore.Application.Abstractions;
using Bookstore.Application.Auth;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Repositories;
using NSubstitute;

namespace Bookstore.Tests.Unit;

/// <summary>Regras do login.</summary>
public class AuthServiceTests
{
    private static readonly User Admin = new("admin@teste.local", "hash-da-senha", Roles.Admin);
    private static readonly AccessToken Token = new("token-gerado", new DateTimeOffset(2026, 1, 1, 1, 0, 0, TimeSpan.Zero));

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokens = Substitute.For<ITokenService>();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _users.GetByEmailAsync("admin@teste.local", Arg.Any<CancellationToken>()).Returns(Admin);
        _hasher.Verify("senha-certa", "hash-da-senha").Returns(true);
        _tokens.Generate(Admin).Returns(Token);
        _service = new AuthService(_users, _hasher, _tokens);
    }

    [Theory]
    [InlineData("admin@teste.local")]
    [InlineData(" ADMIN@Teste.Local ")]
    public async Task Login_WithValidCredentials_ReturnsToken(string email)
    {
        var response = await _service.LoginAsync(new LoginRequest { Email = email, Password = "senha-certa" }, default);

        Assert.Equal(Token.Value, response.AccessToken);
        Assert.Equal(Token.ExpiresAt, response.ExpiresAt);
    }

    [Fact]
    public async Task Login_DoesNotRevealWhetherEmailExists()
    {
        var wrongPassword = await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _service.LoginAsync(new LoginRequest { Email = "admin@teste.local", Password = "errada" }, default));
        var unknownEmail = await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _service.LoginAsync(new LoginRequest { Email = "ninguem@teste.local", Password = "senha-certa" }, default));

        Assert.Equal(wrongPassword.Message, unknownEmail.Message);
        // O hash também é conferido sem usuário, para o tempo de resposta não denunciar a diferença.
        _hasher.Received(1).Verify("senha-certa", null);
    }
}
