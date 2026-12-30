using Bookstore.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            // Mapeia excecoes de dominio e banco para status HTTP padronizados (ProblemDetails)
            var (statusCode, title, detail) = ex switch
            {
                BookNotFoundException => (StatusCodes.Status404NotFound, "Recurso nao encontrado", ex.Message),
                DuplicateBookException => (StatusCodes.Status409Conflict, "Conflito de duplicidade", ex.Message),
                ArgumentException => (StatusCodes.Status400BadRequest, "Dados invalidos", ex.Message),
                DbUpdateException dbEx when dbEx.InnerException?.Message.Contains("23505") == true
                    => (StatusCodes.Status409Conflict, "Conflito de duplicidade", "Ja existe um livro cadastrado com este ISBN."),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno", "Ocorreu um erro inesperado ao processar a requisicao.")
            };

            if (statusCode >= 500)
                logger.LogError(ex, "Erro nao tratado em {Method} {Path}", context.Request.Method, context.Request.Path);
            else
                logger.LogWarning("Requisicao rejeitada ({StatusCode}) em {Method} {Path}: {Detail}",
                    statusCode, context.Request.Method, context.Request.Path, detail);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = statusCode,
                title,
                detail,
                traceId = context.TraceIdentifier
            });
        }
    }
}
