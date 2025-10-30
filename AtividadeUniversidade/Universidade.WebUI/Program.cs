using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Universidade.Aplicacao.Interfaces;
using Universidade.Aplicacao.Servicos;
using Universidade.Dominio.Entidades;
using Universidade.Infraestrutura.Data;

var builder = WebApplication.CreateBuilder(args);

// Conexão (modifique conforme seu ambiente)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=localhost\\SQLEXPRESS;Database=SistemaUniversidadeDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// IoC / DI
builder.Services.AddScoped<IUnidadeTrabalho, UnidadeTrabalho>();
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
builder.Services.AddScoped<IFabricaRepositorio, FabricaRepositorio>();
builder.Services.AddScoped<IAlunoServico, AlunoServico>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Alunos}/{action=Index}/{id?}");

app.Run();
