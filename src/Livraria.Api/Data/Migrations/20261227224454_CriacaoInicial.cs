using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Livraria.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Livros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Autor = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Isbn = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    AnoPublicacao = table.Column<int>(type: "int", nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livros", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Livros",
                columns: new[] { "Id", "AnoPublicacao", "Autor", "Categoria", "Isbn", "Preco", "Quantidade", "Titulo" },
                values: new object[,]
                {
                    { 1, 2008, "Robert C. Martin", "Tecnologia", "9780132350884", 189.90m, 12, "Clean Code" },
                    { 2, 2003, "Eric Evans", "Tecnologia", "9780321125217", 249.00m, 5, "Domain-Driven Design" },
                    { 3, 2018, "Martin Fowler", "Tecnologia", "9780134757599", 219.50m, 7, "Refactoring" },
                    { 4, 2019, "David Thomas e Andrew Hunt", "Tecnologia", "9780135957059", 199.90m, 9, "The Pragmatic Programmer" },
                    { 5, 1994, "Erich Gamma", "Tecnologia", "9780201633610", 229.00m, 4, "Design Patterns" },
                    { 6, 1899, "Machado de Assis", "Literatura Brasileira", "9788535910663", 39.90m, 20, "Dom Casmurro" },
                    { 7, 1881, "Machado de Assis", "Literatura Brasileira", "9788535911664", 42.90m, 15, "Memórias Póstumas de Brás Cubas" },
                    { 8, 1956, "João Guimarães Rosa", "Literatura Brasileira", "9788535908466", 89.90m, 6, "Grande Sertão: Veredas" },
                    { 9, 1977, "Clarice Lispector", "Literatura Brasileira", "9788532508126", 44.90m, 10, "A Hora da Estrela" },
                    { 10, 1949, "George Orwell", "Ficção", "9788535914849", 54.90m, 18, "1984" },
                    { 11, 1954, "J.R.R. Tolkien", "Fantasia", "9788595084759", 79.90m, 8, "O Senhor dos Anéis: A Sociedade do Anel" },
                    { 12, 2011, "Yuval Noah Harari", "História", "9788525432186", 69.90m, 0, "Sapiens" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Livros_Isbn",
                table: "Livros",
                column: "Isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Livros_Titulo",
                table: "Livros",
                column: "Titulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Livros");
        }
    }
}
