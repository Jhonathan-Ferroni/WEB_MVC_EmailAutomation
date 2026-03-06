using System;
using System.Linq;
using WEB_MVC_EmailAutomation.Data;
using WEB_MVC_EmailAutomation.Models;
using WEB_MVC_EmailAutomation.Services;

namespace WEB_MVC_EmailAutomation;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("  INICIANDO O AUTOMACAO DE ANIVERSARIOS");
        Console.WriteLine("========================================\n");

        // 1. Pegamos a data e o ano atual do sistema para basear nossos cálculos
        DateTime dataAtual = DateTime.Now.Date; // Pega só a data de hoje, zerando as horas (00:00:00)
        int anoAtual = dataAtual.Year;

        // 2. Instanciamos o nosso serviço de e-mail (que criamos no passo anterior)
        var emailService = new EmailService();

        // 3. Abrimos a conexão com o banco de dados via Entity Framework
        // O bloco 'using' garante que a conexão com o MySQL será fechada e limpa da memória ao final do processo
        using (var db = new AppDbContext())
        {
            Console.WriteLine("-> Conectando ao banco de dados MySQL...");

            // 4. BUSCA INTELIGENTE: Trazemos APENAS os clientes que AINDA NÃO receberam cupom este ano.
            // Isso é fundamental para a performance. Se você tiver 50.000 clientes, não faz sentido 
            // trazer todos para a memória. O '.ToList()' executa o 'SELECT' no MySQL agora.
            var clientesElegiveis = db.Clientes
                                      .Where(c => c.AnoUltimoCupom != anoAtual)
                                      .ToList();

            Console.WriteLine($"-> Encontrados {clientesElegiveis.Count} cliente(s) aguardando verificação de data.\n");

            int cuponsEnviados = 0; // Contador para sabermos quantos e-mails saíram de fato na execução de hoje

            // 5. Vamos analisar cada cliente retornado do banco, um por um
            foreach (var cliente in clientesElegiveis)
            {
                // Montamos a data de aniversário dele PROJETADA PARA O ANO ATUAL
                // Exemplo: Se ele nasceu em 15/03/1990, montamos uma data para 15/03/2026
                DateTime proximoAniversario = new DateTime(anoAtual, cliente.DataAniversario.Month, cliente.DataAniversario.Day);

                // Se o aniversário dele este ano JÁ PASSOU da data de hoje, significa que o 
                // próximo aniversário é só no ano que vem.
                if (proximoAniversario < dataAtual)
                {
                    proximoAniversario = proximoAniversario.AddYears(1);
                }

                // Calculamos a diferença exata de dias entre o aniversário e o dia de hoje
                TimeSpan diferenca = proximoAniversario - dataAtual;

                // 6. A REGRA DE NEGÓCIO: Faltam 14 dias ou menos?
                // (O '>= 0' garante que não vamos enviar para um aniversário que já passou caso o robô falhe num dia)
                if (diferenca.TotalDays <= 14 && diferenca.TotalDays >= 0)
                {
                    Console.WriteLine($"Processando: {cliente.Nome} (Faltam {diferenca.TotalDays} dias para o aniversário)...");

                    // Chamamos o nosso serviço isolado para fazer o disparo real do e-mail
                    bool sucesso = emailService.EnviarCupomAniversario(cliente.Nome, cliente.Email);

                    // Se o envio deu certo (não deu erro de SMTP, internet caiu, etc)...
                    if (sucesso)
                    {
                        // 7. Atualizamos a "trava" de segurança no C# para o ano atual.
                        // Assim, amanhã ele não vai receber o mesmo e-mail.
                        cliente.AnoUltimoCupom = anoAtual;
                        cuponsEnviados++;

                        Console.WriteLine($"  [SUCESSO] Cupom enviado para {cliente.Email}");
                    }
                    else
                    {
                        Console.WriteLine($"  [FALHA] Não foi possível enviar para {cliente.Email}");
                    }
                }
            }

            Console.WriteLine("\n----------------------------------------");

            // 8. O GRAND FINALE: Salvar as alterações no Banco de Dados
            // O Entity Framework é muito inteligente: ele rastreou quais clientes tiveram o 'AnoUltimoCupom' alterado.
            // O 'SaveChanges()' vai montar um comando 'UPDATE Clientes SET...' apenas para os que receberam e-mail hoje,
            // e mandar tudo de uma só vez para o MySQL.
            if (cuponsEnviados > 0)
            {
                Console.WriteLine("Salvando as atualizações no banco de dados...");
                db.SaveChanges();
                Console.WriteLine($"{cuponsEnviados} registro(s) atualizado(s) com sucesso no MySQL!");
            }
            else
            {
                Console.WriteLine("Nenhum cliente está na janela de 14 dias para receber o cupom hoje.");
            }
        }

        Console.WriteLine("========================================");
        Console.WriteLine("  PROCESSAMENTO FINALIZADO");
        Console.WriteLine("========================================");
    }
}