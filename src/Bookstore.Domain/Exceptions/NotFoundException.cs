namespace Bookstore.Domain.Exceptions;

/// <summary>O registro pedido não existe.</summary>
public class NotFoundException(string message) : Exception(message);
