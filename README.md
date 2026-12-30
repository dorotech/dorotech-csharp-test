# Bookstore API - Desafio Back-end DoroTech

API REST desenvolvida em **C# / .NET 8.0** para gerenciamento de estoque de livros, utilizando Entity Framework Core, PostgreSQL, autenticacao JWT e documentacao interativa via Swagger.

## Stack e bibliotecas

- **.NET 8.0** (ASP.NET Core Web API)
- **Entity Framework Core 8** + **Npgsql** (PostgreSQL 16)
- **JWT Bearer** (autenticacao com acesso publico para leitura e perfil `Admin` para escrita)
- **Swagger / Swashbuckle** (com suporte a Bearer Token e comentarios XML)
- **Serilog** (logs estruturados no console e em arquivo diario em `logs/`)
- **xUnit + Moq** (testes unitarios de dominio e servicos)
- **Docker / Docker Compose**

## Estrutura do projeto

```text
src/
  Bookstore.Domain/          Entidade Book, excecoes de dominio e contrato IBookRepository
  Bookstore.Application/     DTOs, validacoes de entrada e BookService (regras de negocio)
  Bookstore.Infrastructure/  AppDbContext, Fluent API, Migrations, DbSeeder e BookRepository
  Bookstore.Api/             Controllers, JWT, ExceptionHandlingMiddleware, Swagger e Serilog
tests/
  Bookstore.Tests/           Testes unitarios (Book e BookService)
scripts/
  init.sql                   Script SQL idempotente gerado a partir das migrations do EF Core
```

## Como executar

### Opcao 1: Docker Compose (mais rapido)

Sobe o banco PostgreSQL 16 e a API juntos. Na inicializacao, a API aplica as migrations e popula 10 livros iniciais automaticamente (se a tabela estiver vazia):

```bash
docker compose up --build
```

Swagger disponivel em: `http://localhost:8080/swagger`

### Opcao 2: Localmente com .NET 8 SDK

1. Garanta um banco PostgreSQL disponivel e configure a connection string em `src/Bookstore.Api/appsettings.Development.json` (arquivo ignorado no Git) ou na variavel de ambiente `ConnectionStrings__DefaultConnection`:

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

As migrations e o seed inicial rodam automaticamente ao iniciar. Caso prefira criar a estrutura manualmente no banco, o script SQL esta em `scripts/init.sql`.

## Autenticacao no Swagger

A consulta de livros e publica (nao exige autenticacao). As operacoes de criacao, edicao e exclusao exigem token JWT com perfil `Admin`.

1. Execute `POST /api/auth/login` com as credenciais de teste:
   - **Username:** `admin`
   - **Password:** `DoroTech@2026`
2. Copie o valor de `accessToken` retornado.
3. Clique em **Authorize** no topo do Swagger, cole apenas o token (sem o prefixo `Bearer `) e confirme.

## Endpoints

| Metodo | Rota | Acesso | Descricao |
| --- | --- | --- | --- |
| `POST` | `/api/auth/login` | Publico | Gera o token JWT de administrador |
| `GET` | `/api/books` | Publico | Lista livros ordenados de forma ascendente pelo titulo, com paginacao e filtros (`title`, `author`, `category`, `onlyInStock`, `page`, `pageSize`) |
| `GET` | `/api/books/{id}` | Publico | Retorna os detalhes de um livro pelo ID |
| `POST` | `/api/books` | Admin (JWT) | Cadastra um novo livro (valida entrada e bloqueia duplicidade por ISBN ou Titulo + Autor retornando `409 Conflict`) |
| `PUT` | `/api/books/{id}` | Admin (JWT) | Atualiza um livro existente (impede colisao de duplicidade com outros registros) |
| `DELETE` | `/api/books/{id}` | Admin (JWT) | Remove um livro do estoque |

## Testes automatizados

```bash
dotnet test
```

## Logs

Os logs de requisicoes, eventos de negocio e erros tratados/nao tratados sao gravados no console e em arquivos diarios na pasta `logs/bookstore-YYYYMMDD.log`.
