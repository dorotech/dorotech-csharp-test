namespace Livraria.Api.Services;

/// <summary>
/// Lançada quando e-mail ou senha estão errados. A API responde 401.
/// </summary>
public class CredenciaisInvalidasException : Exception
{
    public CredenciaisInvalidasException()
        : base("E-mail ou senha inválidos.")
    {
    }
}
