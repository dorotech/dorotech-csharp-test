namespace Bookstore.Tests.Integration;

/// <summary>Ordenação, filtros e paginação executados pelo PostgreSQL.</summary>
public class BookSearchIntegrationTests(DatabaseFixture database) : IntegrationTest(database)
{
    /// <summary>
    /// A ordem vem do collation en_US.utf8 do banco: maiúsculas e acentos não separam os títulos
    /// e os espaços são ignorados. Por isso "Água Viva" (aguaviva) vem antes de "A Hora da Estrela" (ahoradaestrela).
    /// </summary>
    [Fact]
    public async Task Search_OrdersByTitleUsingDatabaseCollation()
    {
        string[] expected =
            ["1984", "Ábaco", "abelha", "Água Viva", "A Hora da Estrela", "Elefante", "Épicos", "Zebra", "zero"];
        // Grava na ordem inversa, para o teste não passar por coincidência.
        await SaveAsync(expected.Reverse().Select((title, index) => NewBook(title, index)).ToArray());

        Assert.Equal(expected, await SearchTitlesAsync());
    }

    [Fact]
    public async Task Search_CombinesFilters()
    {
        await SaveAsync(
            NewBook("Dom Casmurro", 1, "Machado de Assis", "Garnier", 1899, 5),
            NewBook("Dom Casmurro", 2, "Machado de Assis", "Ática", 1990, 0),
            NewBook("Dom Quixote", 3, "Miguel de Cervantes", "Garnier", 1899, 5),
            NewBook("Quincas Borba", 4, "Machado de Assis", "Garnier", 1891, 5));

        var page = await SearchAsync(
            "?title=DOM&author=machado&publisher=garn&yearFrom=1890&yearTo=1900&inStock=true&isbn=000000-0000-001");

        Assert.Equal("0000000000001", Assert.Single(page.Items).Isbn);
        Assert.Equal(1, page.TotalItems);
        Assert.Equal(["Dom Casmurro"], await SearchTitlesAsync("?inStock=false"));
        Assert.Equal(["Quincas Borba"], await SearchTitlesAsync("?yearTo=1898"));
    }

    [Fact]
    public async Task Search_TreatsWildcardsAsText()
    {
        await SaveAsync(NewBook("100% Lucro", 1), NewBook("1000 Receitas", 2), NewBook("snake_case", 3));

        Assert.Equal(["100% Lucro"], await SearchTitlesAsync("?title=100%25"));
        Assert.Equal(["snake_case"], await SearchTitlesAsync("?title=_"));
    }

    /// <summary>Limitação documentada: a busca não diferencia maiúsculas, mas diferencia acentos.</summary>
    [Fact]
    public async Task Search_IsAccentSensitive()
    {
        await SaveAsync(NewBook("Água Viva", 1));

        Assert.Equal(["Água Viva"], await SearchTitlesAsync("?title=ÁGUA"));
        Assert.Empty(await SearchTitlesAsync("?title=agua"));
    }

    [Fact]
    public async Task Search_PagesNeverRepeatOrSkipBooks()
    {
        // Títulos iguais são o pior caso: só o desempate pelo Id mantém as páginas estáveis.
        await SaveAsync(Enumerable.Range(1, 7).Select(i => NewBook("Mesmo título", i, $"Autor {i}")).ToArray());

        var ids = new List<Guid>();
        for (var number = 1; number <= 3; number++)
        {
            var page = await SearchAsync($"?page={number}&pageSize=3");
            Assert.Equal(7, page.TotalItems);
            Assert.Equal(3, page.TotalPages);
            ids.AddRange(page.Items.Select(b => b.Id));
        }

        Assert.Equal(7, ids.Count);
        Assert.Equal(7, ids.Distinct().Count());
    }
}
