using Livraria.Api.Data;
using Livraria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Api.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly LivrariaDbContext _context;

    public UsuarioRepository(LivrariaDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email)
    {
        return await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AdicionarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
}
