using Microsoft.EntityFrameworkCore;
using ProdutoApi.Data;
using ProdutoApi.Repositories;
using ProdutoApi.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ===== Serviços =====

// Configura o DbContext com MySQL (Pomelo)
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// Registra o repositório na injeção de dependência
// AddScoped = uma instância por requisição HTTP
builder.Services
    .AddScoped<IProdutoRepository, ProdutoRepository>();

// Controllers + JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions
            .PropertyNamingPolicy = null;
    });

// Swagger para documentação da API
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// CORS (permitir acesso do frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ===== Pipeline de Requisições =====

/*
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
