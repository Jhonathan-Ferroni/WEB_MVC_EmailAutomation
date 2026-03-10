using WEB_MVC_EmailAutomation.Data;

namespace WEB_MVC_EmailAutomation.Services;

public class EmailBackgroundService : BackgroundService
{
    private readonly ILogger<EmailBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;

    // Injetamos o Logger (para escrever no terminal) e o ServiceProvider (para pegar o banco de dados)
    public EmailBackgroundService(ILogger<EmailBackgroundService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("===============================================");
        _logger.LogInformation("🤖 O Robô de E-mails acordou!");
        _logger.LogInformation("===============================================");

        // O robô vai ficar neste loop "infinito" enquanto o site estiver no ar
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation($"[{DateTime.Now:HH:mm:ss}] Robô:verificando banco de dados em busca de aniversariantes...");

            try
            {
                // Como é um serviço de background, precisamos criar um "Scope" para acessar o Banco de Dados com segurança
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

                    int anoAtual = DateTime.Now.Year;
                    DateTime dataAtual = DateTime.Now.Date;
                    int cuponsEnviados = 0;

                    // 1. Busca os clientes elegíveis
                    var clientesElegiveis = db.Clientes.Where(c => c.AnoUltimoCupom != anoAtual).ToList();

                    // 2. Aplica a sua regra de negócio original dos 14 dias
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
                            _logger.LogInformation($"Robô: A processar {cliente.Nome} (Faltam {diferenca.TotalDays} dias)");

                            // Chama o serviço de e-mail atualizado (de forma assíncrona)
                            bool sucesso = await emailService.EnviarCupomAniversarioAsync(cliente.Nome, cliente.Email);

                            if (sucesso)
                            {
                                cliente.AnoUltimoCupom = anoAtual;
                                cuponsEnviados++;
                            }
                        }
                    }

                    // 3. Salva as atualizações de AnoUltimoCupom no banco de dados
                    if (cuponsEnviados > 0)
                    {
                        await db.SaveChangesAsync();
                        _logger.LogInformation($"✅ Robô: Processamento concluído. {cuponsEnviados} e-mail(s) foram enviados com sucesso hoje!");
                    }
                    else
                    {
                        _logger.LogInformation("💤 Robô: Nenhum cliente está na janela de 14 dias hoje.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Robô: Ocorreu um erro ao processar os e-mails: {ex.Message}");
            }

            // O robô "dorme" por 1 minuto antes de checar novamente (Ideal para testes locais)
            await Task.Delay(TimeSpan.FromMinutes(1440), stoppingToken);
        }
    }
}