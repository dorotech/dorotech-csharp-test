using Livraria.Api.Models;

namespace Livraria.Api.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);

    Task AdicionarAsync(Usuario usuario);
}
