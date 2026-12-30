namespace Bookstore.Domain.Entities;

/// <summary>Perfis de acesso. São constantes porque [Authorize(Roles = ...)] exige um valor constante.</summary>
public static class Roles
{
    public const string Admin = "Admin";
}
