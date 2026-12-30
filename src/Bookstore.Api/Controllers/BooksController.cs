using Bookstore.Application.Books;
using Bookstore.Application.Common;
using Bookstore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

/// <summary>Consulta e manutenção dos livros do estoque.</summary>
[ApiController]
[Route("api/books")]
public class BooksController(BookService service) : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    /// <summary>Lista os livros em ordem crescente de título, com filtros e paginação.</summary>
    /// <param name="query">Filtros opcionais e paginação.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="200">Página de livros. Vem vazia se nada for encontrado.</response>
    /// <response code="400">Algum parâmetro é inválido.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResponse<BookResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    public async Task<ActionResult<PagedResponse<BookResponse>>> Search(
        [FromQuery] BookQuery query, CancellationToken cancellationToken)
        => await service.SearchAsync(query, cancellationToken);

    /// <summary>Consulta um livro pelo identificador.</summary>
    /// <param name="id">Identificador do livro.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="200">Livro encontrado.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<BookResponse>> GetById(Guid id, CancellationToken cancellationToken)
        => await service.GetByIdAsync(id, cancellationToken);

    /// <summary>Cadastra um livro.</summary>
    /// <param name="request">Dados do livro.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="201">Livro cadastrado. O cabeçalho Location traz o endereço dele.</response>
    /// <response code="400">Algum campo é inválido.</response>
    /// <response code="409">O livro já está cadastrado.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">O usuário não é administrador.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<BookResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<ActionResult<BookResponse>> Create(BookRequest request, CancellationToken cancellationToken)
    {
        var book = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    /// <summary>Edita um livro. Todos os campos são substituídos.</summary>
    /// <param name="id">Identificador do livro.</param>
    /// <param name="request">Novos dados do livro.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="200">Livro atualizado.</response>
    /// <response code="400">Algum campo é inválido.</response>
    /// <response code="404">Livro não encontrado.</response>
    /// <response code="409">Outro livro já tem esses dados.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">O usuário não é administrador.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<ActionResult<BookResponse>> Update(Guid id, BookRequest request, CancellationToken cancellationToken)
        => await service.UpdateAsync(id, request, cancellationToken);

    /// <summary>Exclui um livro definitivamente.</summary>
    /// <param name="id">Identificador do livro.</param>
    /// <param name="cancellationToken">Cancela a operação se o cliente desconectar.</param>
    /// <response code="204">Livro excluído.</response>
    /// <response code="404">Livro não encontrado.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">O usuário não é administrador.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
