using System;
using System.Linq;
using System.Threading.Tasks; // Necessário para o Task
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_MVC_EmailAutomation.Data;
using WEB_MVC_EmailAutomation.Services;

namespace WEB_MVC_EmailAutomation.Controllers;

public class AutomacaoController : Controller
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;

    public AutomacaoController(AppDbContext db, EmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    // 1. Transformamos a ação em async Task
    public async Task<IActionResult> DispararEmails()
    {
        int anoAtual = DateTime.Now.Year;
        DateTime dataAtual = DateTime.Now.Date;
        int cuponsEnviados = 0;
        string logMensagem = "";

        // Trazendo a lista do banco
        var clientesElegiveis = await _db.Clientes.Where(c => c.AnoUltimoCupom != anoAtual).ToListAsync();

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
                // 2. AQUI ESTÁ A CORREÇÃO! Usando o novo nome com "await"
                bool sucesso = await _emailService.EnviarCupomAniversarioAsync(cliente.Nome, cliente.Email);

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
            // 3. Aproveitamos para salvar de forma assíncrona também
            await _db.SaveChangesAsync();
            logMensagem += $"<br/><strong>TOTAL: {cuponsEnviados} registro(s) atualizado(s) no MySQL!</strong>";
        }
        else
        {
            logMensagem = "Nenhum cliente está na janela de 14 dias para receber o cupom hoje.";
        }

        return Content(logMensagem, "text/html");
    }
}