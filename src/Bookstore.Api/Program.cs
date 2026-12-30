var builder = WebApplication.CreateBuilder(args);

// Registro dos serviços no contêiner de injeção de dependência.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Pipeline HTTP: a ordem das chamadas é a ordem de execução em cada requisição.
// O Swagger fica ligado em todos os ambientes porque é a interface de avaliação da API.
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
