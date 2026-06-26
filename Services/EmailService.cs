using MailKit.Net.Smtp;
using MimeKit;

namespace AccesBlocWeb.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task TrimiteNotificare(string subiect, string continut)
        {
            var host = _config["EmailSettings:SmtpHost"];
            var port = int.Parse(_config["EmailSettings:SmtpPort"]);
            var emailFrom = _config["EmailSettings:EmailFrom"];
            var password = _config["EmailSettings:Password"];
            var emailAdmin = _config["EmailSettings:EmailAdmin"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Acces Bloc SRL", emailFrom));
            message.To.Add(new MailboxAddress("Admin", emailAdmin));
            message.Subject = subiect;
            message.Body = new TextPart("html") { Text = continut };

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(emailFrom, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}