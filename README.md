# Livraria API

API REST para uma livraria gerenciar o estoque de livros. A consulta é pública; cadastrar, editar e excluir exigem login de administrador com token JWT. Os testes podem ser feitos pelo Swagger.

> **Versão do .NET:** o projeto usa **.NET 8** (SDK 8.0.100 ou mais novo da série 8.0), e não o .NET 5 citado no enunciado.

## Tecnologias

| Item | Versão |
|---|---|
| .NET / ASP.NET Core | 8.0 |
| Entity Framework Core (SQL Server) | 8.0.34 |
| Banco de dados | SQL Server (Express, Developer ou LocalDB) |
| Autenticação | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.34) |
| Documentação | Swagger (Swashbuckle 6.4.0) |
| Logs | Serilog 8.0.3 (console e arquivo) |
| Testes | xUnit |

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server: Express, Developer, LocalDB (vem com o Visual Studio) ou um container Docker

## Como rodar

Todos os comandos abaixo são executados na **raiz do repositório** (a pasta que tem o `Livraria.sln`).

### 1. Configurar os segredos (user-secrets)

A string de conexão, a chave do JWT e a senha do administrador **não ficam no repositório**. Em desenvolvimento, elas são lidas do [user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) do .NET, que guarda os valores fora da pasta do projeto, no perfil do usuário.

**String de conexão.** Escolha a que corresponde ao seu SQL Server:

```bash
# SQL Server Express (login do Windows)
dotnet user-secrets set "ConnectionStrings:LivrariaDb" "Server=.\SQLEXPRESS;Database=LivrariaDb;Trusted_Connection=True;TrustServerCertificate=True" --project src/Livraria.Api

# LocalDB (Visual Studio)
dotnet user-secrets set "ConnectionStrings:LivrariaDb" "Server=(localdb)\MSSQLLocalDB;Database=LivrariaDb;Trusted_Connection=True;TrustServerCertificate=True" --project src/Livraria.Api

# SQL Server com usuário e senha (ex.: Docker)
dotnet user-secrets set "ConnectionStrings:LivrariaDb" "Server=localhost,1433;Database=LivrariaDb;User Id=sa;Password=SUA_SENHA;TrustServerCertificate=True" --project src/Livraria.Api
```

**Chave do JWT** (qualquer texto com **no mínimo 32 caracteres**):

```bash
dotnet user-secrets set "Jwt:Chave" "troque-por-um-texto-aleatorio-com-32-caracteres-ou-mais" --project src/Livraria.Api
```

> Para gerar uma chave aleatória no PowerShell:
> `$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)`

**Usuário administrador** (criado automaticamente na primeira execução):

```bash
dotnet user-secrets set "Admin:Email" "admin@livraria.com" --project src/Livraria.Api
dotnet user-secrets set "Admin:Senha" "EscolhaUmaSenha@123" --project src/Livraria.Api
```

Para conferir o que foi configurado: `dotnet user-secrets list --project src/Livraria.Api`

> Se a string de conexão ou a chave do JWT estiverem faltando, a API não sobe e mostra no terminal o comando que falta rodar. Se `Admin:Email`/`Admin:Senha` faltarem, a API sobe, mas nenhum administrador é criado (aparece um aviso no log).
>
> Fora do ambiente de desenvolvimento, os mesmos valores podem ser passados por variáveis de ambiente: `ConnectionStrings__LivrariaDb`, `Jwt__Chave`, `Admin__Email` e `Admin__Senha`.

### 2. Subir a API

```bash
dotnet run --project src/Livraria.Api
```

Abra **http://localhost:5048/swagger**.

Na primeira execução, a API **cria o banco, aplica as migrations, insere 12 livros de exemplo e cria o administrador** sem precisar de nenhum comando extra. No Visual Studio, basta abrir o `Livraria.sln` e rodar o perfil `http`.

Para aplicar as migrations manualmente, use a ferramenta `dotnet-ef`, que já está registrada no repositório:

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project src/Livraria.Api
```

As migrations ficam em [`src/Livraria.Api/Data/Migrations`](src/Livraria.Api/Data/Migrations).

## Como testar pelo Swagger

1. **Consulta pública:** em `GET /api/livros`, clique em **Try it out** e depois em **Execute**. Funciona sem login.
2. **Sem login:** tente `POST /api/livros`. A resposta é **401**.
3. **Login:** em `POST /api/auth/login`, envie o e-mail e a senha configurados no passo 1:
   ```json
   { "email": "admin@livraria.com", "senha": "EscolhaUmaSenha@123" }
   ```
   Copie o valor de `token` da resposta.
4. Clique no botão **Authorize** (cadeado no topo), cole **só o token** (sem escrever "Bearer") e confirme.
5. Agora `POST`, `PUT` e `DELETE` em `/api/livros` funcionam. O corpo do `POST` já vem com um exemplo válido.
6. Envie o mesmo `POST` duas vezes: a segunda resposta é **409** (ISBN já cadastrado).

As rotas com cadeado no Swagger são as que exigem perfil Admin.

## Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/auth/login` | Público | Login. Devolve um token JWT válido por 60 minutos. |
| GET | `/api/livros` | Público | Lista os livros em ordem alfabética de título, com filtros e paginação. |
| GET | `/api/livros/{id}` | Público | Busca um livro pelo id. |
| POST | `/api/livros` | Admin | Cadastra um livro. |
| PUT | `/api/livros/{id}` | Admin | Edita um livro. |
| DELETE | `/api/livros/{id}` | Admin | Exclui um livro. |

**Filtros e paginação de `GET /api/livros`** (todos opcionais):

| Parâmetro | Descrição | Padrão |
|---|---|---|
| `titulo` | Parte do título | — |
| `autor` | Parte do nome do autor | — |
| `categoria` | Parte da categoria | — |
| `pagina` | Número da página (a partir de 1) | 1 |
| `tamanhoPagina` | Livros por página (de 1 a 100) | 10 |

Os filtros não diferenciam maiúsculas de minúsculas e podem ser combinados. Exemplo: `/api/livros?autor=machado&pagina=1&tamanhoPagina=5`.

A resposta traz `itens`, `pagina`, `tamanhoPagina`, `totalItens` e `totalPaginas`.

## Regras de negócio e validações

- **ISBN único:** antes de salvar, hífens e espaços são removidos (`978-0-13-235088-4` vira `9780132350884`). A API recusa o ISBN se outro livro já usa o mesmo número. A tabela também tem um **índice único** no ISBN, que barra a duplicação mesmo com duas requisições ao mesmo tempo.
- **Formato do ISBN:** ISBN-13 (13 dígitos) ou ISBN-10 (10 dígitos, podendo terminar em X).
- **Campos obrigatórios:** título (até 200 caracteres), autor (até 150), categoria (até 100) e ISBN.
- **Ano de publicação:** de 1450 até o ano atual.
- **Preço:** maior que zero.
- **Quantidade:** zero ou mais.
- **Senha do administrador:** guardada como hash (PBKDF2, pelo `PasswordHasher` do ASP.NET Core), nunca em texto puro.

## Respostas de erro

Todos os erros seguem o padrão **ProblemDetails** (RFC 9110) e trazem um `traceId`. Com ele, dá para achar o erro correspondente no arquivo de log.

| Código | Quando |
|---|---|
| 400 | Dados inválidos (a resposta lista o erro de cada campo) ou paginação inválida |
| 401 | Token ausente, inválido ou expirado; ou e-mail e senha errados no login |
| 403 | Usuário autenticado sem perfil Admin |
| 404 | Livro ou rota inexistente |
| 409 | ISBN já cadastrado |
| 500 | Erro inesperado. A resposta é genérica, sem detalhes internos; o detalhe vai só para o log. |

## Logs

Os logs aparecem no console e também são gravados em arquivo, em `src/Livraria.Api/logs/livraria-AAAAMMDD.log` (um arquivo por dia, guardados por 30 dias). Eles registram:

- cada requisição (método, rota, status e tempo de resposta);
- cadastro, edição e exclusão de livros;
- tentativas recusadas (ISBN repetido, login inválido);
- erros inesperados, com o stack trace completo.

A pasta `logs/` está no `.gitignore`. As configurações ficam na seção `Serilog` do `appsettings.json`.

## Testes

```bash
dotnet test
```

São 19 testes unitários do `LivroService` e da regra do ISBN. Eles cobrem cadastro válido, ISBN repetido (inclusive escrito com hífens), edição com ISBN de outro livro e livro não encontrado (busca, edição e exclusão). Os testes usam um repositório em memória (`FakeLivroRepository`), então não precisam de banco de dados.

## Estrutura do projeto

```
Livraria.sln
src/Livraria.Api/
├── Controllers/    Recebem as requisições HTTP (LivrosController, AuthController)
├── Services/       Regras de negócio, login, geração do token e exceções de negócio
├── Repositories/   Acesso ao banco com Entity Framework
├── Models/         Entidades do banco (Livro, Usuario) e perfis
├── DTOs/           Dados de entrada e saída da API, com as validações
├── Data/           DbContext, migrations, dados de exemplo e criação do admin
├── Middlewares/    Tratamento global de exceções
└── Swagger/        Cadeado do Swagger só nas rotas protegidas
tests/Livraria.Tests/
├── Fakes/          Repositório em memória usado nos testes
└── Services/       Testes do LivroService e do IsbnHelper
```

O fluxo de uma requisição é: **Controller → Service → Repository → banco**. Cada camada depende só da interface da camada seguinte (`ILivroService`, `ILivroRepository`), recebida por injeção de dependência. Por isso dá para testar o serviço sem banco.

## Massa de dados

A migration inicial insere 12 livros de exemplo, de várias categorias (Tecnologia, Literatura Brasileira, Ficção, Fantasia e História). Há mais de um livro do mesmo autor, para testar os filtros, e um livro com estoque zero. São 12 livros justamente para a listagem padrão, de 10 por página, ter 2 páginas.

---

## Desafio para Back-end Developer na DoroTech - C# .NET

#### Requisitos Gerais:

Uma livraria da cidade teve um aumento no número de seus exemplares e está com um problema para identificar todos os livros que possui em estoque. 
Para ajudar a livraria foi solicitado a você desenvolver uma aplicação web para gerenciar estes exemplares. Requisitos:


* O sistema deverá mostrar todos os livros cadastrados ordenados de forma ascendente pelo nome.
* Ao persistir, validar se o livro já foi cadastrado.
* O sistema deverá permitir consultar, criar, editar e excluir um livro.
* Os livros devem ser persistidos em um banco de dados.
* Criar algum mecanismo de log de registro e de erro.

#### Requisitos Técnicos:

* Configurar o Swagger na aplicação (fundamental), pois será usado para testes.
* Incluir mecanismo de autenticação no Swagger, usando Token JWT (Bearer).
* Para a persistência dos dados deve ser utilizado o Entity Framework.
* Como banco de dados, pode ser usado MySQL, PostgreSQL ou SQL Server.
* Utilizar migrations ou Gerar Scripts e disponibilizá-los um uma pasta.
* Incluir git.ignore no repositório para não subir arquivos de compilação.


#### Observações:
* O sistema deverá ser desenvolvido na plataforma .NET com C#.
	(preferêncialmente 5.0+, caso for usado outra versão, informar no pull-request)
* Deve conter autenticação com dois níveis de acesso, um administrador e um público, o usuário de nível 
	público não terá autenticação, ou seja, terá acesso livre a consulta de livros
* Atenção aos princípio do SOLID.
* Não é necessária a criação de front-end, o teste será feito pelo Swagger UI.

#### Diferenciais do desafio:
* Aplicação das boas práticas do DDD, TDD, Design Patterns, SOLID e Clean Code.
* A modelagem dos dados não será fornecida, de propósito. Desejamos avaliar a sua capacidade de abstração.
* A API deverá realizar tratamento de entrada de dados e retornar códigos de erro quando aplicáveis.
* Criar massa de dados para que seja possível verificar o funcionamento das lógicas propostas.
* Incluir parâmetros de paginação e campos de filtro nos métodos de consulta (GET).
* Documentar, via código-fonte, os campos, parâmetros e dados de retorno da API para exibição no Swagger.


## Como deverá ser entregue:

    1. Faça um fork deste repositório;
    2. Realize o teste;
    3. Adicione seu currículo na raiz do repositório;
    4. Envie-nos o PULL-REQUEST para que seja avaliado.



## C# Back-end Challenge (English)

#### General requirements:

A bookstore in town has had an increase in the number of its copies and is having a problem identifying all the books it has in stock.
To help the bookstore, you were asked to develop a web application to manage these copies. Requirements:


* The system should show all registered books sorted in ascending order by name.
* When persisting, validate if the book has already been registered.
* The system should allow consulting, creating, editing and deleting books.
* Books must be persisted in a database.
* Create some logging and error logging mechanism.

#### Technical requirements:

* Configure Swagger in the application (fundamental), as it will be used for testing.
* Include authentication mechanism in Swagger, using JWT Token (Bearer).
* For data persistence, Entity Framework must be used.
* As a database, MySQL, PostgreSQL or SQL Server can be used.
* Use migrations or Generate Scripts and make them available in a folder.
* Include git.ignore in the repository to avoid uploading deployment files.


#### Comments:
* The system must be developed on the .NET platform with C#.
(preferably 5.0+, if another version is used, inform the pull-request)
* Must contain authentication with two levels of access, an administrator and a public, user level
public will not have authentication, that is, it will have free access to consult books
* Attention to the principles of SOLID.
* No front-end creation required, testing will be done by Swagger UI.

#### Challenge differentials:
* Application of DDD, TDD, Design Patterns, SOLID and Clean Code best practices.
* Data modeling will not be provided on purpose. We wish to assess your capacity for abstraction.
* The API must perform data entry handling and return error codes when applicable.
* Create mass of data so that it is possible to verify the functioning of the proposed logics.
* Include pagination parameters and filter fields in query (GET) methods.
* Document, via source code, the API fields, parameters and return data for display in Swagger.


## How it should be delivered:

    1. Fork this repository;
    2. Carry out the test;
    3. Add your CV to the repository root;
    4. Send us the PULL-REQUEST to be evaluated.
