using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Services;
using Livraria.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace Livraria.Tests.Services;

public class LivroServiceTests
{
    private readonly FakeLivroRepository _repository;
    private readonly LivroService _service;

    public LivroServiceTests()
    {
        _repository = new FakeLivroRepository();
        _service = new LivroService(_repository, NullLogger<LivroService>.Instance);

        // Livro que já existe no "banco" em todos os testes.
        _repository.Livros.Add(new Livro
        {
            Id = 1,
            Titulo = "Clean Code",
            Autor = "Robert C. Martin",
            Categoria = "Tecnologia",
            Isbn = "9780132350884",
            AnoPublicacao = 2008,
            Preco = 189.90m,
            Quantidade = 12
        });
    }

    private static LivroRequest NovoLivroRequest(string isbn = "978-85-220-0583-4")
    {
        return new LivroRequest
        {
            Titulo = "  O Pequeno Príncipe  ",
            Autor = "Antoine de Saint-Exupéry",
            Categoria = "Infantil",
            Isbn = isbn,
            AnoPublicacao = 1943,
            Preco = 34.90m,
            Quantidade = 10
        };
    }

    // ---------- Cadastro válido ----------

    [Fact]
    public async Task CriarAsync_ComDadosValidos_SalvaLivroERetornaComId()
    {
        var resposta = await _service.CriarAsync(NovoLivroRequest());

        Assert.Equal(2, resposta.Id);
        Assert.Equal("O Pequeno Príncipe", resposta.Titulo);
        Assert.Equal(34.90m, resposta.Preco);
        Assert.Equal(2, _repository.Livros.Count);
    }

    [Fact]
    public async Task CriarAsync_ComIsbnComHifensEEspacos_SalvaSoOsDigitos()
    {
        var resposta = await _service.CriarAsync(NovoLivroRequest(isbn: "978-85-220 0583-4"));

        Assert.Equal("9788522005834", resposta.Isbn);
        Assert.Equal("9788522005834", _repository.Livros.Single(l => l.Id == resposta.Id).Isbn);
    }

    // ---------- ISBN repetido ----------

    [Fact]
    public async Task CriarAsync_ComIsbnRepetido_LancaIsbnDuplicadoException()
    {
        var request = NovoLivroRequest(isbn: "9780132350884");

        await Assert.ThrowsAsync<IsbnDuplicadoException>(() => _service.CriarAsync(request));
        Assert.Single(_repository.Livros);
    }

    [Fact]
    public async Task CriarAsync_ComIsbnRepetidoEscritoComHifens_LancaIsbnDuplicadoException()
    {
        var request = NovoLivroRequest(isbn: "978-0-13-235088-4");

        await Assert.ThrowsAsync<IsbnDuplicadoException>(() => _service.CriarAsync(request));
        Assert.Single(_repository.Livros);
    }

    [Fact]
    public async Task AtualizarAsync_ComIsbnDeOutroLivro_LancaIsbnDuplicadoException()
    {
        var outro = await _service.CriarAsync(NovoLivroRequest());
        var request = NovoLivroRequest(isbn: "9780132350884");

        await Assert.ThrowsAsync<IsbnDuplicadoException>(() => _service.AtualizarAsync(outro.Id, request));
    }

    [Fact]
    public async Task AtualizarAsync_MantendoOProprioIsbn_NaoConsideraDuplicado()
    {
        var request = NovoLivroRequest(isbn: "9780132350884");
        request.Preco = 99.90m;

        var resposta = await _service.AtualizarAsync(1, request);

        Assert.Equal(99.90m, resposta.Preco);
    }

    // ---------- Livro não encontrado ----------

    [Fact]
    public async Task ObterPorIdAsync_LivroInexistente_LancaLivroNaoEncontradoException()
    {
        await Assert.ThrowsAsync<LivroNaoEncontradoException>(() => _service.ObterPorIdAsync(999));
    }

    [Fact]
    public async Task AtualizarAsync_LivroInexistente_LancaLivroNaoEncontradoException()
    {
        await Assert.ThrowsAsync<LivroNaoEncontradoException>(
            () => _service.AtualizarAsync(999, NovoLivroRequest()));
    }

    [Fact]
    public async Task RemoverAsync_LivroInexistente_LancaLivroNaoEncontradoException()
    {
        await Assert.ThrowsAsync<LivroNaoEncontradoException>(() => _service.RemoverAsync(999));
        Assert.Single(_repository.Livros);
    }

    [Fact]
    public async Task ObterPorIdAsync_LivroExistente_RetornaOLivro()
    {
        var resposta = await _service.ObterPorIdAsync(1);

        Assert.Equal("Clean Code", resposta.Titulo);
    }
}
