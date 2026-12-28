using Livraria.Api.DTOs;

namespace Livraria.Api.Services;

public interface ILivroService
{
    Task<ResultadoPaginado<LivroResponse>> ListarAsync(LivroFiltroRequest filtro);

    /// <exception cref="LivroNaoEncontradoException">Quando o livro não existe.</exception>
    Task<LivroResponse> ObterPorIdAsync(int id);

    /// <exception cref="IsbnDuplicadoException">Quando o ISBN já está cadastrado.</exception>
    Task<LivroResponse> CriarAsync(LivroRequest request);

    /// <exception cref="LivroNaoEncontradoException">Quando o livro não existe.</exception>
    /// <exception cref="IsbnDuplicadoException">Quando o ISBN pertence a outro livro.</exception>
    Task<LivroResponse> AtualizarAsync(int id, LivroRequest request);

    /// <exception cref="LivroNaoEncontradoException">Quando o livro não existe.</exception>
    Task RemoverAsync(int id);
}
