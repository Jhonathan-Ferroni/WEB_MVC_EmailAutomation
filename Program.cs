using Microsoft.EntityFrameworkCore;
using WEB_MVC_EmailAutomation.Data;
using WEB_MVC_EmailAutomation.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Liga o suporte para Controllers e Views (Telas HTML)
builder.Services.AddControllersWithViews();

// 2. Avisa o sistema Web que o EmailService existe
builder.Services.AddScoped<EmailService>();

builder.Services.AddHostedService<EmailBackgroundService>();

// 3. Puxa a string de conexão de forma segura e limpa
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// Configurações padrão da Web
app.UseStaticFiles(); // Permite usar CSS e JS
app.UseRouting();
app.UseAuthorization();

// Rota padrão do site MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); // Liga o servidor (Fica rodando para sempre!)