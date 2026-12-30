using Bookstore.Domain.Entities;
using Bookstore.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Bookstore.Tests.Unit;

/// <summary>Hash de senha, geração do token e validação das opções do JWT.</summary>
public class SecurityTests
{
    private static readonly DateTimeOffset Now = new(2026, 6, 15, 12, 0, 0, TimeSpan.Zero);

    private static JwtOptions ValidOptions() => new()
    {
        Issuer = "emissor",
        Audience = "publico",
        Key = new string('k', 32),
        ExpirationMinutes = 60
    };

    [Fact]
    public void PasswordHasher_VerifiesOnlyTheRightPassword()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("segredo");

        Assert.DoesNotContain("segredo", hash);
        Assert.True(hasher.Verify("segredo", hash));
        Assert.False(hasher.Verify("outro", hash));
        Assert.False(hasher.Verify("segredo", null));
    }

    [Fact]
    public void Token_CarriesUserRoleAndExpiration()
    {
        var user = new User("admin@teste.local", "hash", Roles.Admin);
        var service = new JwtTokenService(Options.Create(ValidOptions()), new FixedClock(Now));

        var token = service.Generate(user);
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token.Value);

        Assert.Equal(Now.AddMinutes(60), token.ExpiresAt);
        Assert.Equal(token.ExpiresAt.UtcDateTime, jwt.ValidTo);
        Assert.Equal("emissor", jwt.Issuer);
        Assert.Equal(["publico"], jwt.Audiences);
        Assert.Equal(user.Id.ToString(), jwt.Subject);
        Assert.Equal(Roles.Admin, jwt.GetClaim("role").Value);
        Assert.DoesNotContain(jwt.Claims, c => c.Value == "hash");
    }

    [Fact]
    public void JwtOptions_RequireStrongKeyAndPositiveExpiration()
    {
        Assert.True(ValidOptions().IsValid());

        var shortKey = ValidOptions();
        shortKey.Key = new string('k', 31);
        Assert.False(shortKey.IsValid());

        var noExpiration = ValidOptions();
        noExpiration.ExpirationMinutes = 0;
        Assert.False(noExpiration.IsValid());

        Assert.False(new JwtOptions().IsValid());
    }
}
