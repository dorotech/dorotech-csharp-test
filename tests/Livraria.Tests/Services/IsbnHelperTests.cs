using Livraria.Api.Services;

namespace Livraria.Tests.Services;

public class IsbnHelperTests
{
    [Theory]
    [InlineData("978-0-13-235088-4", "9780132350884")]
    [InlineData("978 0 13 235088 4", "9780132350884")]
    [InlineData("0-13-235088-x", "013235088X")]
    public void Normalizar_RemoveHifensEEspacos(string entrada, string esperado)
    {
        Assert.Equal(esperado, IsbnHelper.Normalizar(entrada));
    }

    [Theory]
    [InlineData("9780132350884", true)]  // ISBN-13
    [InlineData("013235088X", true)]     // ISBN-10 com X no final
    [InlineData("0132350882", true)]     // ISBN-10 só com dígitos
    [InlineData("123", false)]           // curto demais
    [InlineData("978013235088A", false)] // letra no ISBN-13
    [InlineData("X132350882", false)]    // X fora do final
    public void FormatoValido_AceitaSomenteIsbn10Ou13(string isbn, bool esperado)
    {
        Assert.Equal(esperado, IsbnHelper.FormatoValido(isbn));
    }
}
