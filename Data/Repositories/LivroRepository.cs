using dorotech_csharp_test.Business;
using dorotech_csharp_test.Business.Interfaces.Repositories;
using dorotech_csharp_test.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace dorotech_csharp_test.Data.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly DorotechContext _context;

    public LivroRepository(DorotechContext context)
    {
        _context = context;
    }

    public async Task<List<Livro>> ObeterTodosLivros()
    {
        return await _context.Livros
            .OrderBy(l => l.Nome)
            .ToListAsync();
    }

    public Task<bool> ExisteLivroComNome(string livroNome)
    {
        return _context.Livros.AnyAsync(l => l.Nome == livroNome);
    }

    public async Task Adicionar(Livro livro)
    {
        await _context.Livros.AddAsync(livro);
        await _context.SaveChangesAsync();
    }

    public async Task<Livro?> ObterLivroPeloId(Guid id)
    {
        return await _context.Livros.FindAsync(id);
    }

    public async Task<Livro> Delete(Guid id)
    { 
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
            throw new Exception("Livro Não encontrado");
        
        _context.Livros.Remove(livro); //remove o livro 
        await _context.SaveChangesAsync(); //Salva no Banco 
        return livro;
    }

    public async Task<Livro> Update(Guid id, Livro livroAtualizado)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
        {
            throw new Exception("Livro não encontrado");
        }
        
        
        livro.Nome = livroAtualizado.Nome;
        livro.Descricao = livroAtualizado.Descricao;
        livro.Estoque = livroAtualizado.Estoque;
        livro.Preco = livroAtualizado.Preco;
        
        _context.Livros.Update(livro);
        await _context.SaveChangesAsync();

        return livro;
    }
}
