# Bookstore API

API para gerenciar o estoque de livros de uma livraria, feita para o [desafio de Back-end C# .NET da DoroTech](https://github.com/dorotech/dorotech-csharp-test).

- **Consulta pública:** listar (em ordem de título, com filtros e paginação) e ver um livro.
- **Só administrador:** cadastrar, editar e excluir, com login por token JWT.
- **Sem duplicados:** a regra é checada no serviço e garantida por índices únicos no banco.

**Tecnologias:** .NET 10, ASP.NET Core, Entity Framework Core, PostgreSQL, Swagger (Swashbuckle), Serilog, xUnit e Testcontainers.

## Como rodar

Você precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e do [Docker](https://www.docker.com/products/docker-desktop/) aberto. Rode na raiz do repositório:

```bash
docker compose up -d
dotnet run --project src/Bookstore.Api
```

Acesse **http://localhost:5080/swagger**.

Em desenvolvimento, a API cria as tabelas e insere 21 livros e o administrador ao iniciar. Reiniciar não duplica nada.

## Como testar pelo Swagger

1. Abra `GET /api/books` e execute: funciona sem login.
2. Execute `POST /api/auth/login` com o administrador de desenvolvimento:
   ```json
   { "email": "admin@bookstore.local", "password": "Admin@DevOnly123" }
   ```
3. Copie o `accessToken` da resposta, clique em **Authorize** e cole **apenas o token**, sem a palavra `Bearer`.
4. Use `POST`, `PUT` e `DELETE` em `/api/books`. O `POST` já vem com um exemplo válido; executá-lo duas vezes mostra o erro 409.

O token vale por 60 minutos.

## Endpoints

| Método e rota | Acesso | Respostas |
|---|---|---|
| `POST /api/auth/login` | Público | 200, 400, 401 |
| `GET /api/books` | Público | 200, 400 |
| `GET /api/books/{id}` | Público | 200, 404 |
| `POST /api/books` | Admin | 201, 400, 401, 403, 409 |
| `PUT /api/books/{id}` | Admin | 200, 400, 401, 403, 404, 409 |
| `DELETE /api/books/{id}` | Admin | 204, 401, 403, 404 |

Os erros seguem o formato ProblemDetails (RFC 7807). Os de validação trazem as mensagens por campo.

Parâmetros de `GET /api/books`, todos opcionais e combináveis:

| Parâmetro | Efeito |
|---|---|
| `title`, `author`, `publisher` | Contém o trecho, sem diferenciar maiúsculas |
| `isbn` | ISBN completo, com ou sem hífens |
| `yearFrom`, `yearTo` | Intervalo do ano de publicação |
| `inStock` | `true`: com exemplares; `false`: sem exemplares |
| `page` | Página, a partir de 1 (padrão 1) |
| `pageSize` | Itens por página, de 1 a 100 (padrão 10) |

## Quando um livro é duplicado

Um livro já está cadastrado se houver outro com:

- o **mesmo ISBN**, sem considerar hífens e espaços; ou
- a **mesma combinação de título, autor, editora e ano**, sem considerar maiúsculas, acentos e espaços extras.

Duas edições do mesmo livro, com editora ou ano diferentes, são livros distintos. Por isso título e autor, sozinhos, não bastam para recusar.

A segunda regra usa a coluna `DuplicateKey`, calculada pela entidade. O serviço checa antes de gravar, para dar uma mensagem clara. Se duas requisições passarem pela checagem ao mesmo tempo, o índice único barra a segunda e a API responde 409.

## Testes

```bash
# Todos (exige Docker)
dotnet test

# Só os que não precisam de Docker
dotnet test --filter "Category!=Integration"

# Só os de integração
dotnet test --filter "Category=Integration"
```

| Pasta | O que cobre | Docker |
|---|---|---|
| `Unit` | Regras do domínio, serviços, paginação, segurança e tratamento de erros | Não |
| `Api` | Autorização (401 e 403) e documento do Swagger, com a API em memória | Não |
| `Integration` | Ordenação, filtros, CRUD, corrida de duplicados, seed e login em um PostgreSQL real | Sim |

Os testes de integração sobem um PostgreSQL descartável com o Testcontainers e aplicam nele as migrations reais. Eles não usam o banco do `docker-compose`.

## Banco de dados

Fora do ambiente de desenvolvimento, as migrations não rodam sozinhas. Há duas opções:

**1. Migrations pelo EF Core**

```bash
dotnet tool restore
dotnet ef database update --project src/Bookstore.Infrastructure --startup-project src/Bookstore.Api
```

O comando usa as configurações de desenvolvimento, a menos que você defina as variáveis de ambiente abaixo. Ele também executa o seed, se `Seed:Enabled` for `true`.

**2. Script SQL**

[`scripts/create-database.sql`](scripts/create-database.sql) cria a mesma estrutura e pode ser executado mais de uma vez. Ele **não inclui o seed**, ou seja, nem os livros nem o administrador.

## Configuração

Os valores de [`appsettings.Development.json`](src/Bookstore.Api/appsettings.Development.json) servem apenas para desenvolvimento local. Em produção, use variáveis de ambiente:

| Variável | Uso |
|---|---|
| `ConnectionStrings__Bookstore` | Conexão com o PostgreSQL |
| `Jwt__Key` | Chave que assina o token, com 32 bytes ou mais. Sem ela a API não inicia |
| `Seed__Enabled`, `Seed__AdminEmail`, `Seed__AdminPassword` | Massa de dados e administrador (desligado por padrão) |

Os logs vão para o console e para `logs/`, com um arquivo por dia. Senhas e tokens não são registrados.

## Arquitetura

```
src/
  Bookstore.Domain          Entidades, regras e contratos dos repositórios. Não depende de nada.
  Bookstore.Application     Casos de uso (serviços) e dados de entrada e saída.
  Bookstore.Infrastructure  EF Core, migrations, seed, JWT e hash de senha.
  Bookstore.Api             Controllers, Swagger, autenticação e tratamento de erros.
tests/
  Bookstore.Tests
```

O domínio define o que precisa por interfaces, e a infraestrutura as implementa. Assim, as regras podem ser testadas sem banco nem HTTP.

| Escolha | Motivo |
|---|---|
| **Entidade com `set` privado** | O livro só muda por `Create` e `Update`, que validam tudo. Não existe livro inválido em memória. |
| **Repository** | Os serviços não conhecem o EF Core, e o erro de índice único do PostgreSQL é traduzido em um só lugar. |
| **Injeção de dependência** | Permite trocar o repositório e o relógio nos testes. |
| **Options** | Configuração tipada e conferida ao iniciar: a API não sobe com uma chave JWT fraca. |
| **Sem Unit of Work próprio** | O `DbContext` já cumpre esse papel. |
| **Sem interface nos serviços** | Só existe uma implementação de cada. A interface não traria ganho. |
| **Tratador global de exceções** | Os controllers ficam sem `try/catch`, e os erros saem sempre no mesmo formato. |
| **Seed com `UseSeeding`** | O `HasData` exige valores fixos, e aqui há hash com salt aleatório, Guids e datas. |

## Limitações conhecidas

- **A busca diferencia acentos:** `agua` não encontra "Água Viva".
- **A ordenação segue o collation do banco** (`en_US.utf8`), que ignora espaços e acentos na primeira comparação. Por isso "Água Viva" vem antes de "A Hora da Estrela". Outro collation pode mudar a ordem.
- **ISBN-10 e ISBN-13 do mesmo livro são tratados como diferentes.** O duplicado ainda é percebido se os outros dados forem iguais.
- **O dígito verificador do ISBN não é conferido**, só o formato.
- **Em edições simultâneas do mesmo livro, vale a última.**
- **O login não limita tentativas.**
- **Os livros do seed têm ISBNs fictícios** e dados ilustrativos.
