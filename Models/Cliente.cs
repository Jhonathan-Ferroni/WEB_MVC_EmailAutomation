namespace WEB_MVC_EmailAutomation.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public DateTime DataAniversario { get; set; }
    public int AnoUltimoCupom { get; set; }
}