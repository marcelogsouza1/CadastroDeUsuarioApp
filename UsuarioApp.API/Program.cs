using Microsoft.EntityFrameworkCore;
using UsuariosApp.CONSOLE.Services;
using UsuariosApp.DOMAIN.Interfaces.Repositories;
using UsuariosApp.DOMAIN.Interfaces.Services;
using UsuariosApp.Infra.Data.Contexts;
using UsuariosApp.Infra.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var connectionStrig = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<SqlContext>(options => options.UseSqlServer(connectionStrig));


builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
