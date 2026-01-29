using dorotech_csharp_test.Business;
using Microsoft.EntityFrameworkCore;

namespace dorotech_csharp_test.Data.Context;

public class DorotechContext : DbContext
{
    public DorotechContext(DbContextOptions<DorotechContext> options) : base(options)
    {
    }
    public DbSet<Livro> Livros { get; set; }
}