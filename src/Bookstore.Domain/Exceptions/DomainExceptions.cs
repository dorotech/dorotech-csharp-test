namespace Bookstore.Domain.Exceptions;

public class BookNotFoundException(Guid id)
    : Exception($"Livro com ID '{id}' não foi encontrado.");

public class DuplicateBookException(string message)
    : Exception(message);
