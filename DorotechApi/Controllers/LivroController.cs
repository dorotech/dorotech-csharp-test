using dorotech_csharp_test.Business;
using dorotech_csharp_test.Business.Services;
using dorotech_csharp_test.DorotechApi.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dorotech_csharp_test.DorotechApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivroController : ControllerBase
{
    private readonly LivroService _livroService;

    public LivroController(LivroService livroService)
    {
        _livroService = livroService;
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LivroReadDto>> PostLivro([FromBody] LivroCreateDto dto)
    {
        var livro = new Livro
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque
        };

        try
        {
            await _livroService.CreateLivro(livro);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message); // erro 409
        }

        var livroRead = new LivroReadDto
        {
            Id = livro.Id,
            Nome = livro.Nome,
            Descricao = livro.Descricao,
            Preco = livro.Preco,
            Estoque = livro.Estoque,
            DataCadastro = livro.DataCadastro
        };

        return CreatedAtAction(nameof(GetLivroById), new { id = livroRead.Id }, livroRead);
    }


    [HttpGet]
    [AllowAnonymous] // permite acesso publico
    public async Task<ActionResult<List<LivroReadDto>>> GetLivros(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? nome = null)
    {
        var livros = await _livroService.ObterTodoslivros(page, pageSize, nome);
        var result = livros.Select(livro => new LivroReadDto
        {
            Id = livro.Id,
            Nome = livro.Nome,
            Descricao = livro.Descricao,
            Preco = livro.Preco,
            Estoque = livro.Estoque,
            DataCadastro = livro.DataCadastro
        }).ToList();

        return Ok (result);
    }


    [HttpGet("{id}")]
    [AllowAnonymous] 
    public async Task<ActionResult<LivroReadDto>> GetLivroById(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("Id Invalido");
        
        var livro = await _livroService.ObterLivroPeloId(id);
        
        if (livro == null)
        {
            return NotFound("Livro nao encontrado");
        }
        
        var livroRead = new LivroReadDto
        {
            Id = livro.Id,
            Nome = livro.Nome,
            Descricao = livro.Descricao,
            Preco = livro.Preco,
            Estoque = livro.Estoque,
            DataCadastro = livro.DataCadastro
        };

        return Ok(livroRead);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteLivro(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("ID invalido");

        try
        {
            await _livroService.Delete(id);
            return NoContent(); //204 sucesso 
        }
        catch (KeyNotFoundException e)
        {
           return NotFound(e.Message); // 404 nao encontrado
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateLivro(Guid id, [FromBody]  Livro dto)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("ID invalido");
        }
        try
        {
            var livro = await _livroService.Upadate(id, dto);
            return NoContent(); //204 A operação foi realizada com sucesso,
                                // mas não há conteúdo para retornar.”
        }
        catch (Exception e)
        {
            return NotFound(e.Message);
        }
    }
}