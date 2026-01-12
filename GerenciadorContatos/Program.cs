using Microsoft.EntityFrameworkCore;
using GerenciadorContatos.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DOS SERVIÇOS ---

// Configura o Banco de Dados (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configura o CORS (Permite que qualquer origem acesse - Vital para o Blazor funcionar)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- 2. CRIAÇÃO AUTOMÁTICA DO BANCO DE DADOS ---
// Este bloco garante que o arquivo .db e as tabelas existam antes da API começar a responder.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Cria a base de dados e tabelas se não existirem
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao criar o banco de dados.");
    }
}

// --- 3. CONFIGURAÇÃO DO PIPELINE (MIDDLEWARE) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Desativamos o HTTPS Redirection para evitar conflitos de porta no teste local
// app.UseHttpsRedirection();

// IMPORTANTE: O UseCors deve vir OBRIGATORIAMENTE antes de Authorization e MapControllers
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
