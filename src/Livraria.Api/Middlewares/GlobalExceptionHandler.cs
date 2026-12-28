using System.Diagnostics;
using Livraria.Api.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Api.Middlewares;

/// <summary>
/// Trata, em um só lugar, toda exceção que sair dos controllers e
/// devolve a resposta no formato ProblemDetails.
/// Erros inesperados viram 500 sem detalhes internos (o detalhe vai só para o log).
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problema = exception switch
        {
            LivroNaoEncontradoException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Livro não encontrado",
                Detail = exception.Message
            },
            IsbnDuplicadoException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "ISBN já cadastrado",
                Detail = exception.Message
            },
            CredenciaisInvalidasException => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Não autorizado",
                Detail = exception.Message
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro interno",
                Detail = "Ocorreu um erro inesperado. Tente novamente mais tarde."
            }
        };

        if (problema.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Erro inesperado em {Metodo} {Caminho} (traceId {TraceId})",
                httpContext.Request.Method, httpContext.Request.Path, Activity.Current?.Id ?? httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = problema.Status!.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problema
        });
    }
}
