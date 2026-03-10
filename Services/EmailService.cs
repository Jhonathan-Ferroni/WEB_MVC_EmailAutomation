using System.Net;
using System.Net.Mail;
namespace WEB_MVC_EmailAutomation.Services;

public class EmailService
{
    private readonly string _smtpHost = "smtp.gmail.com";
    private readonly int _smtpPort = 587;
    private readonly string _emailRemetente = "ferroni.jhonathan2403@gmail.com";
    private readonly string _senhaEmail;

    private readonly ILogger<EmailService> _logger;

    // O construtor agora pede também o IConfiguration
    public EmailService(ILogger<EmailService> logger, IConfiguration config)
    {
        _logger = logger;

        // Puxa os dados mágicos do appsettings.json!
        _senhaEmail = config["EmailSettings:SenderPassword"];
    }
    // Mudamos a assinatura para async Task<bool>
    public async Task<bool> EnviarCupomAniversarioAsync(string nomeCliente, string emailDestino)
    {
        try
        {
            using (SmtpClient smtp = new SmtpClient(_smtpHost, _smtpPort))
            {
                smtp.Credentials = new NetworkCredential(_emailRemetente, _senhaEmail);
                smtp.EnableSsl = true;

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(_emailRemetente);
                    mail.To.Add(emailDestino);

                    mail.Subject = $"Feliz Aniversário Adiantado, {nomeCliente}! Aqui está seu presente 🎁";
                    mail.Body = $"Olá {nomeCliente},\n\n" +
                                $"Vimos que seu aniversário está chegando e não poderíamos deixar passar em branco!\n" +
                                $"Para comemorar, aqui está um cupom exclusivo de 20% de desconto: NIVER20\n\n" +
                                $"Aproveite muito bem o seu dia!\n" +
                                $"Abraços da Equipe.";
                    mail.IsBodyHtml = false;

                    // O disparo agora é feito de forma assíncrona!
                    await smtp.SendMailAsync(mail);
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            // O erro agora é registrado no log oficial do sistema Web
            _logger.LogError($"[ERRO DE ENVIO] Não foi possível enviar e-mail para {emailDestino}. Motivo: {ex.Message}");
            return false;
        }
    }
}