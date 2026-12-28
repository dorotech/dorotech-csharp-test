using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Repositories;

namespace Livraria.Tests.Fakes;

/// <summary>
/// Repositório em memória para testar o serviço sem banco de dados.
/// </summary>
public class FakeLivroRepository : ILivroRepository
{
    public List<Livro> Livros { get; } = new();

    public Task<(List<Livro> Livros, int Total)> ListarAsync(LivroFiltroRequest filtro)
    {
        var livros = Livros
            .OrderBy(l => l.Titulo)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .ToList();

        return Task.FromResult((livros, Livros.Count));
    }

    public Task<Livro?> ObterPorIdAsync(int id)
    {
        return Task.FromResult(Livros.FirstOrDefault(l => l.Id == id));
    }

    public Task<bool> ExisteIsbnAsync(string isbn, int? idIgnorado = null)
    {
        return Task.FromResult(Livros.Any(l => l.Isbn == isbn && l.Id != idIgnorado));
    }

    public Task AdicionarAsync(Livro livro)
    {
        livro.Id = Livros.Count == 0 ? 1 : Livros.Max(l => l.Id) + 1;
        Livros.Add(livro);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Livro livro)
    {
        var indice = Livros.FindIndex(l => l.Id == livro.Id);
        Livros[indice] = livro;
        return Task.CompletedTask;
    }

    public Task RemoverAsync(Livro livro)
    {
        Livros.RemoveAll(l => l.Id == livro.Id);
        return Task.CompletedTask;
    }
}
