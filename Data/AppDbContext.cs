using Microsoft.EntityFrameworkCore;
using WEB_MVC_EmailAutomation.Models;

namespace WEB_MVC_EmailAutomation.Data;

public class AppDbContext : DbContext
{
    //Método construtor obrigatório para o Entity Framework
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
    }

    public DbSet<Cliente> Clientes { get; set; } // Representa a tabela "Clientes" no banco de dados
}