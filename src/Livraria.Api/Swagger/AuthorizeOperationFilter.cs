using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Livraria.Api.Swagger;

/// <summary>
/// Mostra o cadeado no Swagger só nas rotas com [Authorize],
/// para deixar claro que as consultas são públicas.
/// </summary>
public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var exigeLogin = context.MethodInfo
            .GetCustomAttributes(true)
            .OfType<AuthorizeAttribute>()
            .Any();

        if (!exigeLogin)
        {
            return;
        }

        var esquemaBearer = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        };

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [esquemaBearer] = Array.Empty<string>()
        });
    }
}
