using Microsoft.EntityFrameworkCore;
using WEB_MVC_EmailAutomation.Models;

namespace WEB_MVC_EmailAutomation.Data;

public class AppDbContext : DbContext
{
	public DbSet<Cliente> Clientes { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		// Coloque aqui os dados reais do seu MySQL
		string connectionString = "Server=localhost;Database=WEB_MVC_EmailAutomation;Uid=root;Pwd=1234567;";

		// O Pomelo descobre a versão do seu MySQL automaticamente
		optionsBuilder.UseMySql(
			connectionString,
			ServerVersion.AutoDetect(connectionString)
		);
	}
}