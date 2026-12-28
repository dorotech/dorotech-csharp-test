using Livraria.Api.Data;
using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Api.Repositories;

public class LivroRepository : ILivroRepository
{
    // Códigos de erro do SQL Server para violação de índice único.
    private const int ErroIndiceUnico = 2601;
    private const int ErroChaveUnica = 2627;

    private readonly LivrariaDbContext _context;

    public LivroRepository(LivrariaDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Livro> Livros, int Total)> ListarAsync(LivroFiltroRequest filtro)
    {
        IQueryable<Livro> consulta = _context.Livros.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Titulo))
        {
            var titulo = filtro.Titulo.Trim();
            consulta = consulta.Where(l => l.Titulo.Contains(titulo));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Autor))
        {
            var autor = filtro.Autor.Trim();
            consulta = consulta.Where(l => l.Autor.Contains(autor));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Categoria))
        {
            var categoria = filtro.Categoria.Trim();
            consulta = consulta.Where(l => l.Categoria.Contains(categoria));
        }

        var total = await consulta.CountAsync();

        // Ordena por título; o Id desempata para a paginação ficar estável.
        var livros = await consulta
            .OrderBy(l => l.Titulo)
            .ThenBy(l => l.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .ToListAsync();

        return (livros, total);
    }

    public async Task<Livro?> ObterPorIdAsync(int id)
    {
        return await _context.Livros.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> ExisteIsbnAsync(string isbn, int? idIgnorado = null)
    {
        return await _context.Livros.AnyAsync(l => l.Isbn == isbn && l.Id != idIgnorado);
    }

    public async Task AdicionarAsync(Livro livro)
    {
        _context.Livros.Add(livro);
        await SalvarAsync(livro.Isbn);
    }

    public async Task AtualizarAsync(Livro livro)
    {
        _context.Livros.Update(livro);
        await SalvarAsync(livro.Isbn);
    }

    public async Task RemoverAsync(Livro livro)
    {
        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync();
    }

    private async Task SalvarAsync(string isbn)
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql
            && (sql.Number == ErroIndiceUnico || sql.Number == ErroChaveUnica))
        {
            // Duas requisições com o mesmo ISBN ao mesmo tempo podem passar pela
            // verificação do serviço; o índice único do banco barra a segunda.
            throw new IsbnDuplicadoException(isbn);
        }
    }
}
