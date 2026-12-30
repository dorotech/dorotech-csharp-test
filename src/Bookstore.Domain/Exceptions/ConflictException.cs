namespace Bookstore.Domain.Exceptions;

/// <summary>A operação conflita com um registro existente, como um livro já cadastrado.</summary>
public class ConflictException(string message) : Exception(message);
