using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Api.Controllers;

/// <summary>
/// Consulta (pública) e cadastro (somente Admin) de livros.
/// Os erros (404, 409, 500) são tratados pelo GlobalExceptionHandler.
/// </summary>
[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    /// <summary>
    /// Lista os livros em ordem alfabética de título, com filtros e paginação. Rota pública.
    /// </summary>
    /// <param name="filtro">Filtros opcionais (título, autor, categoria) e paginação.</param>
    /// <returns>Uma página de livros.</returns>
    /// <response code="200">Página de livros (pode vir vazia).</response>
    /// <response code="400">Parâmetros de paginação inválidos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ResultadoPaginado<LivroResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResultadoPaginado<LivroResponse>>> Listar([FromQuery] LivroFiltroRequest filtro)
    {
        var resultado = await _livroService.ListarAsync(filtro);
        return Ok(resultado);
    }

    /// <summary>
    /// Busca um livro pelo id. Rota pública.
    /// </summary>
    /// <param name="id">Id do livro.</param>
    /// <returns>O livro encontrado.</returns>
    /// <response code="200">Livro encontrado.</response>
    /// <response code="404">Livro não existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> ObterPorId(int id)
    {
        var livro = await _livroService.ObterPorIdAsync(id);
        return Ok(livro);
    }

    /// <summary>
    /// Cadastra um livro. Somente Admin.
    /// </summary>
    /// <param name="request">Dados do livro.</param>
    /// <returns>O livro cadastrado.</returns>
    /// <response code="201">Livro cadastrado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil Admin.</response>
    /// <response code="409">Já existe livro com o mesmo ISBN.</response>
    [HttpPost]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LivroResponse>> Criar(LivroRequest request)
    {
        var livro = await _livroService.CriarAsync(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro);
    }

    /// <summary>
    /// Edita todos os dados de um livro. Somente Admin.
    /// </summary>
    /// <param name="id">Id do livro.</param>
    /// <param name="request">Novos dados do livro.</param>
    /// <returns>O livro atualizado.</returns>
    /// <response code="200">Livro atualizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil Admin.</response>
    /// <response code="404">Livro não existe.</response>
    /// <response code="409">O ISBN pertence a outro livro.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LivroResponse>> Atualizar(int id, LivroRequest request)
    {
        var livro = await _livroService.AtualizarAsync(id, request);
        return Ok(livro);
    }

    /// <summary>
    /// Exclui um livro. Somente Admin.
    /// </summary>
    /// <param name="id">Id do livro.</param>
    /// <response code="204">Livro excluído.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil Admin.</response>
    /// <response code="404">Livro não existe.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Perfis.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        await _livroService.RemoverAsync(id);
        return NoContent();
    }
}
