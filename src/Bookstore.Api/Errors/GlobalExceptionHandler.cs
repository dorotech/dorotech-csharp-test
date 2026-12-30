using System.Diagnostics;
using Bookstore.Application.Auth;
using Bookstore.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Errors;

/// <summary>Converte exceções em respostas ProblemDetails, como um exception filter global do NestJS.</summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = CreateProblem(exception);

        // Só o log recebe os detalhes de um erro inesperado; a resposta é genérica.
        if (problem.Status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro inesperado em {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = problem.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(
            problem, problem.GetType(), options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }

    private static ProblemDetails CreateProblem(Exception exception) => exception switch
    {
        DomainValidationException e => new ValidationProblemDetails(e.Errors.ToDictionary())
        {
            Status = StatusCodes.Status400BadRequest,
            Title = e.Message
        },
        NotFoundException e => new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Recurso não encontrado.",
            Detail = e.Message
        },
        InvalidCredentialsException e => new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = e.Message
        },
        ConflictException e => new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Livro já cadastrado.",
            Detail = e.Message
        },
        _ => new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Erro interno do servidor."
        }
    };
}
