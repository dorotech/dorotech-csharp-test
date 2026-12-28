namespace Livraria.Api.Services;

/// <summary>
/// Lançada quando o livro pedido não existe. A API responde 404.
/// </summary>
public class LivroNaoEncontradoException : Exception
{
    public LivroNaoEncontradoException(int id)
        : base($"Livro com id {id} não encontrado.")
    {
    }
}
