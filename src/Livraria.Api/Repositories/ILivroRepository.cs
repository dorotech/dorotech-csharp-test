using Livraria.Api.DTOs;
using Livraria.Api.Models;

namespace Livraria.Api.Repositories;

public interface ILivroRepository
{
    /// <summary>
    /// Busca uma página de livros com os filtros informados, em ordem de título.
    /// Devolve os livros da página e o total de livros encontrados.
    /// </summary>
    Task<(List<Livro> Livros, int Total)> ListarAsync(LivroFiltroRequest filtro);

    Task<Livro?> ObterPorIdAsync(int id);

    /// <summary>
    /// Verifica se já existe livro com o ISBN. Use idIgnorado na edição,
    /// para não comparar o livro com ele mesmo.
    /// </summary>
    Task<bool> ExisteIsbnAsync(string isbn, int? idIgnorado = null);

    Task AdicionarAsync(Livro livro);

    Task AtualizarAsync(Livro livro);

    Task RemoverAsync(Livro livro);
}
