using Biblioteca.Application.Interfaces;
using Biblioteca.Application.Services;
using Biblioteca.Infrastructure.Data;
using Biblioteca.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =======================
// EF Core InMemory
// =======================
builder.Services.AddDbContext<BibliotecaDbContext>(options =>
    options.UseInMemoryDatabase("BibliotecaDb"));

// =======================
// Dependency Injection
// =======================
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<IPrestamoService, PrestamoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
