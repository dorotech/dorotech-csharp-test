namespace Bookstore.Application.Auth;

/// <summary>Login recusado. A mensagem não diz se o erro foi no e-mail ou na senha.</summary>
public class InvalidCredentialsException() : Exception("E-mail ou senha inválidos.");
