using LigaDePG.Data;
using LigaDePG.Data.Repositories;
using LigaDePG.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();

// DATAS
builder.Services.AddScoped<PGData>();
builder.Services.AddScoped<PontuacaoData>();
builder.Services.AddScoped<UsuarioData>();
builder.Services.AddScoped<DashboardData>();

// SERVICES
builder.Services.AddScoped<PGService>();
builder.Services.AddScoped<PontuacaoService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<DashboardService>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PG}/{action=Index}/{id?}");

app.Run();