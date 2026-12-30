using Bookstore.Application.Books;
using Microsoft.OpenApi;

namespace Bookstore.Api.Configuration;

/// <summary>Configura o documento do Swagger e o botão Authorize.</summary>
public static class SwaggerSetup
{
    private const string BearerScheme = "Bearer";

    public static IServiceCollection AddSwagger(this IServiceCollection services)
        => services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Bookstore API",
                Version = "v1",
                Description = "Gerencia o estoque de livros de uma livraria. A consulta é pública; "
                    + "cadastrar, editar e excluir exige login de administrador."
            });

            // Comentários /// dos controllers (Api) e dos dados de entrada e saída (Application).
            options.IncludeXmlComments(typeof(Program).Assembly, includeControllerXmlComments: true);
            options.IncludeXmlComments(typeof(BookRequest).Assembly);

            options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Faça login em POST /api/auth/login e cole aqui apenas o accessToken, sem a palavra Bearer."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(BearerScheme, document)] = []
            });
        });
}
