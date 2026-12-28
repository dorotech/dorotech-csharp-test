using Livraria.Api.Models;
using Livraria.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Livraria.Api.Data;

/// <summary>
/// Cria o usuário administrador na primeira execução, com e-mail e senha
/// lidos do user-secrets (Admin:Email e Admin:Senha). Assim a senha não
/// fica no código nem na migration.
/// </summary>
public static class AdminSeeder
{
    public static async Task CriarAdminAsync(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        var repository = services.GetRequiredService<IUsuarioRepository>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<Usuario>>();

        var email = configuration["Admin:Email"]?.Trim().ToLowerInvariant();
        var senha = configuration["Admin:Senha"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            logger.LogWarning("Admin:Email e Admin:Senha não configurados. Nenhum administrador foi criado.");
            return;
        }

        if (await repository.ObterPorEmailAsync(email) is not null)
        {
            return;
        }

        var admin = new Usuario { Email = email, Perfil = Perfis.Admin };
        admin.SenhaHash = passwordHasher.HashPassword(admin, senha);

        await repository.AdicionarAsync(admin);
        logger.LogInformation("Usuário administrador {Email} criado.", email);
    }
}
