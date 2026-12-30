namespace Bookstore.Api.Configuration;

/// <summary>Textos em português para os erros que o próprio ASP.NET gera, como 401 e 403.</summary>
public static class ProblemDetailsSetup
{
    public static IServiceCollection AddProblemDetailsInPortuguese(this IServiceCollection services)
        => services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;
            problem.Title = problem.Status switch
            {
                StatusCodes.Status400BadRequest => "Um ou mais campos são inválidos.",
                StatusCodes.Status401Unauthorized => "Autenticação necessária: envie um token válido.",
                StatusCodes.Status403Forbidden => "Seu perfil não tem permissão para esta operação.",
                StatusCodes.Status404NotFound => "Recurso não encontrado.",
                _ => problem.Title
            };
        });
}
