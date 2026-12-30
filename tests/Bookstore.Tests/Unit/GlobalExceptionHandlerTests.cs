using Bookstore.Api.Errors;
using Bookstore.Application.Auth;
using Bookstore.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Bookstore.Tests.Unit;

/// <summary>Conversão de exceções em status HTTP e o que cada uma registra no log.</summary>
public class GlobalExceptionHandlerTests
{
    private readonly ListLogger<GlobalExceptionHandler> _logger = new();

    private async Task<(int Status, string Body)> HandleAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await new GlobalExceptionHandler(_logger).TryHandleAsync(context, exception, default);

        context.Response.Body.Position = 0;
        return (context.Response.StatusCode, await new StreamReader(context.Response.Body).ReadToEndAsync());
    }

    [Fact]
    public async Task UnexpectedError_IsLoggedButNotExposed()
    {
        var exception = new InvalidOperationException("senha do banco: 123");

        var (status, body) = await HandleAsync(exception);

        Assert.Equal(500, status);
        Assert.DoesNotContain("123", body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Same(exception, entry.Exception);
    }

    [Fact]
    public async Task Conflict_Returns409AndLogsWarning()
    {
        var (status, _) = await HandleAsync(new ConflictException("Já existe um livro com o ISBN 1."));

        Assert.Equal(409, status);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.Contains("ISBN 1", entry.Message);
    }

    [Fact]
    public async Task LoginFailure_Returns401AndLogsWarning()
    {
        var (status, _) = await HandleAsync(new InvalidCredentialsException());

        Assert.Equal(401, status);
        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Entries).Level);
    }

    [Fact]
    public async Task ExpectedErrors_AreNotLogged()
    {
        Assert.Equal(404, (await HandleAsync(new NotFoundException("Livro não encontrado."))).Status);
        Assert.Equal(400, (await HandleAsync(new DomainValidationException(new Dictionary<string, string[]>()))).Status);
        // O servidor web lança esta exceção quando a requisição é grande demais, por exemplo.
        Assert.Equal(413, (await HandleAsync(new BadHttpRequestException("grande demais", 413))).Status);

        Assert.Empty(_logger.Entries);
    }
}
