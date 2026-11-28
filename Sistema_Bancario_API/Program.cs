using DesafioBanco.Data;
using DesafioBanco.Repositories;
using DesafioBanco.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar conexão com MySQL (sistema_bancario_sprint2)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Registrar Injeção de Dependência (Repositories e Services)
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IBancoService, BancoService>();

// 3. Habilitar Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativa a interface visual do Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Prepara o servidor para a pasta wwwroot (Etapa 5)
app.UseAuthorization();
app.MapControllers();

app.Run();