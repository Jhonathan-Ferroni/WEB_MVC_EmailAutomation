using System;
using System.Net;
using System.Net.Mail;

namespace WEB_MVC_EmailAutomation.Services;

public class EmailService
{
    // 1. Configurações do Servidor SMTP
    private readonly string _smtpHost = "smtp.gmail.com";
    private readonly int _smtpPort = 587;
    private readonly string _emailRemetente = "ferroni.jhonathan2403@gmail.com";
    private readonly string _senhaEmail = "nnld kvfq ucwl lejd";

    // 2. Método principal que será chamado pelo Program.cs
    // Retorna "true" se o e-mail for enviado com sucesso, e "false" se der erro.
    public bool EnviarCupomAniversario(string nomeCliente, string emailDestino)
    {
        // O bloco try-catch é crucial aqui. Se a internet cair ou a senha estiver errada,
        // o programa não "crasha" (quebra). Ele apenas captura o erro e avisa no console.
        try
        {
            // O 'using' garante que o C# vai limpar a memória e fechar a conexão de rede 
            // assim que terminar de enviar o e-mail.
            using (SmtpClient smtp = new SmtpClient(_smtpHost, _smtpPort))
            {
                // Passamos as credenciais (seu e-mail e a senha de aplicativo)
                smtp.Credentials = new NetworkCredential(_emailRemetente, _senhaEmail);

                // Ativa a criptografia (obrigatório para Gmail, Outlook, etc.)
                smtp.EnableSsl = true;

                // Montando a "carta" (a mensagem de e-mail em si)
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(_emailRemetente);       // Quem está enviando
                    mail.To.Add(emailDestino);                          // Para quem vai

                    // Assunto do e-mail
                    mail.Subject = $"Feliz Aniversário Adiantado, {nomeCliente}! Aqui está seu presente 🎁";

                    // Corpo do e-mail (O \n pula uma linha)
                    mail.Body = $"Olá {nomeCliente},\n\n" +
                                $"Vimos que seu aniversário está chegando e não poderíamos deixar passar em branco!\n" +
                                $"Para comemorar, aqui está um cupom exclusivo de 20% de desconto: NIVER20\n\n" +
                                $"Aproveite muito bem o seu dia!\n" +
                                $"Abraços da Equipe.";
                    mail.IsBodyHtml = false;

                    // Ação final: aperta o botão de "Enviar"
                    smtp.Send(mail);

                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            // Se algo der errado (senha inválida, sem internet, e-mail do cliente não existe), cai aqui.
            Console.WriteLine($"[ERRO DE ENVIO] Não foi possível enviar e-mail para {emailDestino}. Motivo: {ex.Message}");
            return false;
        }
    }
}