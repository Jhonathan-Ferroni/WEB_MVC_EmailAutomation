using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using WEB_MVC_EmailAutomation.Data;
using WEB_MVC_EmailAutomation.Services;

namespace WEB_MVC_EmailAutomation.Controllers;

public class AutomacaoController : Controller
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;

    // O sistema Web injeta o Banco e o Serviço de Email automaticamente aqui
    public AutomacaoController(AppDbContext db, EmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    // Essa é a Action que será disparada quando você clicar num botão na tela
    public IActionResult DispararEmails()
    {
        int anoAtual = DateTime.Now.Year;
        DateTime dataAtual = DateTime.Now.Date;
        int cuponsEnviados = 0;
        string logMensagem = "";

        // SUA LÓGICA EXATAMENTE COMO ERA ANTES (apenas usando o _db e o _emailService)
        var clientesElegiveis = _db.Clientes.Where(c => c.AnoUltimoCupom != anoAtual).ToList();

        foreach (var cliente in clientesElegiveis)
        {
            DateTime proximoAniversario = new DateTime(anoAtual, cliente.DataAniversario.Month, cliente.DataAniversario.Day);

            if (proximoAniversario < dataAtual)
            {
                proximoAniversario = proximoAniversario.AddYears(1);
            }

            TimeSpan diferenca = proximoAniversario - dataAtual;

            if (diferenca.TotalDays <= 14 && diferenca.TotalDays >= 0)
            {
                bool sucesso = _emailService.EnviarCupomAniversario(cliente.Nome, cliente.Email);

                if (sucesso)
                {
                    cliente.AnoUltimoCupom = anoAtual;
                    cuponsEnviados++;
                    logMensagem += $"Cupom enviado para {cliente.Email} com sucesso!<br/>";
                }
            }
        }

        if (cuponsEnviados > 0)
        {
            _db.SaveChanges(); // Salva no banco de dados
            logMensagem += $"<br/><strong>TOTAL: {cuponsEnviados} registro(s) atualizado(s) no MySQL!</strong>";
        }
        else
        {
            logMensagem = "Nenhum cliente está na janela de 14 dias para receber o cupom hoje.";
        }

        // Em vez de Console.WriteLine, mandamos o resultado para a tela do navegador!
        return Content(logMensagem, "text/html");
    }
}