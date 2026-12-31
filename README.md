# Bookstore API - Desafio Back-end DoroTech

API REST desenvolvida em **C# / .NET 8.0** para gerenciamento de estoque de livros, utilizando Entity Framework Core, PostgreSQL, autenticação JWT e documentação interativa via Swagger.

## Stack e bibliotecas

- **.NET 8.0** (ASP.NET Core Web API)
- **Entity Framework Core 8** + **Npgsql** (PostgreSQL 16)
- **JWT Bearer** (autenticação com acesso público para leitura e perfil `Admin` para escrita)
- **Swagger / Swashbuckle** (com suporte a Bearer Token e comentários XML)
- **Serilog** (logs estruturados no console e em arquivo diário em `logs/`)
- **xUnit + Moq** (testes unitários de domínio e serviços)
- **Docker / Docker Compose**

## Estrutura do projeto

```text
src/
  Bookstore.Domain/          Entidade Book, exceções de domínio e contrato IBookRepository
  Bookstore.Application/     DTOs, validações de entrada e BookService (regras de negócio)
  Bookstore.Infrastructure/  AppDbContext, Fluent API, Migrations, DbSeeder e BookRepository
  Bookstore.Api/             Controllers, JWT, ExceptionHandlingMiddleware, Swagger e Serilog
tests/
  Bookstore.Tests/           Testes unitários (Book e BookService)
scripts/
  init.sql                   Script SQL idempotente gerado a partir das migrations do EF Core
```

## Como executar

### Opção 1: Docker Compose (mais rápido)

Sobe o banco PostgreSQL 16 e a API juntos. Na inicialização, a API aplica as migrations e popula 10 livros iniciais automaticamente (se a tabela estiver vazia):

```bash
docker compose up --build
```

Swagger disponível em: `http://localhost:8080/swagger`

### Opção 2: Localmente com .NET 8 SDK

1. Garanta um banco PostgreSQL disponível e configure a connection string em `src/Bookstore.Api/appsettings.Development.json` (arquivo ignorado no Git) ou na variável de ambiente `ConnectionStrings__DefaultConnection`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=bookstore;Username=postgres;Password=postgres"
  }
}
```

2. Execute a API:

```bash
dotnet run --project src/Bookstore.Api
```

As migrations e o seed inicial rodam automaticamente ao iniciar. Caso prefira criar a estrutura manualmente no banco, o script SQL está em `scripts/init.sql`.

## Autenticação no Swagger

A consulta de livros é pública (não exige autenticação). As operações de criação, edição e exclusão exigem token JWT com perfil `Admin`.

1. Execute `POST /api/auth/login` com as credenciais de teste:
   - **Username:** `admin`
   - **Password:** `DoroTech@2026`
2. Copie o valor de `accessToken` retornado.
3. Clique em **Authorize** no topo do Swagger, cole apenas o token (sem o prefixo `Bearer `) e confirme.

## Endpoints

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| `POST` | `/api/auth/login` | Público | Gera o token JWT de administrador |
| `GET` | `/api/books` | Público | Lista livros ordenados de forma ascendente pelo título, com paginação e filtros (`title`, `author`, `category`, `onlyInStock`, `page`, `pageSize`) |
| `GET` | `/api/books/{id}` | Público | Retorna os detalhes de um livro pelo ID |
| `POST` | `/api/books` | Admin (JWT) | Cadastra um novo livro (valida entrada e bloqueia duplicidade por ISBN ou Título + Autor retornando `409 Conflict`) |
| `PUT` | `/api/books/{id}` | Admin (JWT) | Atualiza um livro existente (impede colisão de duplicidade com outros registros) |
| `DELETE` | `/api/books/{id}` | Admin (JWT) | Remove um livro do estoque |

## Testes automatizados

```bash
dotnet test
```

## Logs

Os logs de requisições, eventos de negócio e erros tratados/não tratados são gravados no console e em arquivos diários na pasta `logs/bookstore-YYYYMMDD.log`.
