using System.Diagnostics;
using System.Text;
using Livraria.Api.Data;
using Livraria.Api.Middlewares;
using Livraria.Api.Models;
using Livraria.Api.Repositories;
using Livraria.Api.Services;
using Livraria.Api.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Logs no console e em arquivo (pasta logs/), configurados na seção "Serilog" do appsettings.json.
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

// A string de conexão fica no user-secrets (veja o README), nunca no repositório.
var connectionString = builder.Configuration.GetConnectionString("LivrariaDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "String de conexão 'LivrariaDb' não configurada. Use: dotnet user-secrets set \"ConnectionStrings:LivrariaDb\" \"<sua conexão>\"");
}

// A chave do JWT também fica no user-secrets. HMAC-SHA256 exige no mínimo 32 caracteres.
var jwtOptions = builder.Configuration.GetSection(JwtOptions.Secao).Get<JwtOptions>() ?? new JwtOptions();
if (jwtOptions.Chave.Length < 32)
{
    throw new InvalidOperationException(
        "Chave JWT não configurada ou curta demais (mínimo 32 caracteres). Use: dotnet user-secrets set \"Jwt:Chave\" \"<sua chave>\"");
}

builder.Services.AddDbContext<LivrariaDbContext>(options => options.UseSqlServer(connectionString));

// Injeção de dependência: o controller recebe o serviço, e o serviço recebe o repositório.
builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<ILivroService, LivroService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.Secao));

// Autenticação JWT: valida assinatura, emissor, público e validade do token.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Emissor,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Publico,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Chave)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        // Respostas 401 e 403 no formato ProblemDetails.
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = "Bearer";
                await EscreverProblema(context.HttpContext, StatusCodes.Status401Unauthorized, "Não autorizado",
                    "Faça login e envie um token válido no cabeçalho Authorization (Bearer).");
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await EscreverProblema(context.HttpContext, StatusCodes.Status403Forbidden, "Acesso negado",
                    "Seu perfil não tem permissão para esta operação.");
            }
        };
    });

builder.Services.AddAuthorization();

// Tratamento global de exceções e respostas de erro no formato ProblemDetails.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    // traceId em toda resposta de erro: com ele dá para achar o erro no arquivo de log.
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions.TryAdd("traceId", Activity.Current?.Id ?? context.HttpContext.TraceIdentifier);
});

// Registra os controllers e o Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Livraria API",
        Version = "v1",
        Description = "Gerenciamento do estoque de livros. Consultas são públicas; " +
                      "cadastrar, editar e excluir exigem login de administrador (JWT)."
    });

    // Lê os comentários /// do código (gerados no arquivo XML do build).
    var arquivoXml = Path.Combine(AppContext.BaseDirectory, "Livraria.Api.xml");
    options.IncludeXmlComments(arquivoXml);

    // Botão "Authorize": o usuário cola o token e o Swagger envia "Authorization: Bearer <token>".
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Faça login em POST /api/auth/login e cole aqui só o token (sem \"Bearer\")."
    });

    options.OperationFilter<AuthorizeOperationFilter>();
});

var app = builder.Build();

// Um log por requisição: método, caminho, status e tempo de resposta.
// Fica antes do tratador de exceções para registrar o status final (404, 409...).
app.UseSerilogRequestLogging();

// Captura as exceções de tudo que vem depois e responde em ProblemDetails.
app.UseExceptionHandler();
// Erros sem corpo (ex.: rota inexistente) também saem em ProblemDetails.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Em desenvolvimento, cria o banco e aplica as migrations ao iniciar.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<LivrariaDbContext>();
        db.Database.Migrate();
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "Livraria API";
        // Mantém o token depois de recarregar a página.
        options.EnablePersistAuthorization();
    });
}

// Cria o administrador (dados do user-secrets) se ainda não existir.
using (var scope = app.Services.CreateScope())
{
    await AdminSeeder.CriarAdminAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Escreve uma resposta de erro no mesmo formato usado pelo resto da API.
static async Task EscreverProblema(HttpContext httpContext, int status, string titulo, string detalhe)
{
    var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
    await problemDetailsService.WriteAsync(new ProblemDetailsContext
    {
        HttpContext = httpContext,
        ProblemDetails = new ProblemDetails { Status = status, Title = titulo, Detail = detalhe }
    });
}
