using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;

namespace Bookstore.Domain.Repositories;

/// <summary>Acesso aos livros gravados. O domínio define o contrato; a infraestrutura o implementa.</summary>
public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Procura outro livro com o mesmo ISBN ou a mesma DuplicateKey. Ignora o próprio livro.</summary>
    Task<Book?> FindDuplicateAsync(Book book, CancellationToken cancellationToken);

    void Add(Book book);

    void Remove(Book book);

    /// <summary>Grava as alterações pendentes.</summary>
    /// <exception cref="ConflictException">O banco recusou um livro duplicado.</exception>
    /// <exception cref="NotFoundException">O livro foi excluído por outra requisição.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
