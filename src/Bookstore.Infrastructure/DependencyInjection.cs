using Bookstore.Application.Abstractions;
using Bookstore.Domain.Repositories;
using Bookstore.Infrastructure.Persistence;
using Bookstore.Infrastructure.Persistence.Repositories;
using Bookstore.Infrastructure.Persistence.Seed;
using Bookstore.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Infrastructure;

/// <summary>Registra os serviços desta camada, como um módulo do NestJS.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SeedOptions>()
            .Bind(configuration.GetSection(SeedOptions.SectionName))
            .Validate(o => o.IsValid(), "Com Seed:Enabled = true, informe Seed:AdminEmail e Seed:AdminPassword.")
            .ValidateOnStart();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.IsValid(), "Configure Jwt:Issuer, Jwt:Audience, Jwt:ExpirationMinutes e Jwt:Key (32 bytes ou mais).")
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<DatabaseSeeder>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddDbContext<BookstoreDbContext>((provider, options) =>
        {
            var connectionString = configuration.GetConnectionString("Bookstore")
                ?? throw new InvalidOperationException("Configure a connection string ConnectionStrings:Bookstore.");
            var seeder = provider.GetRequiredService<DatabaseSeeder>();

            // O EF Core chama o seed depois de Migrate() e de "dotnet ef database update".
            options.UseNpgsql(connectionString)
                .UseSeeding((context, _) => seeder.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => seeder.SeedAsync(context, cancellationToken));
        });

        return services;
    }
}
