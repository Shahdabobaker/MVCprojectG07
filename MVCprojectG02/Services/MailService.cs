using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MVCprojectG02.Models;
using MVCprojectG02.Settings;

namespace MVCprojectG02.Services;

public class MailService : IMailService
{
    private readonly MailSettings _settings;

    public MailService(IOptions<MailSettings> options)
    {
        _settings = options.Value;
    }

    public void SendEmail(Email email)
    {
        var mail = new MimeMessage { Subject = email.Subject };
        mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
        mail.To.Add(MailboxAddress.Parse(email.To));
        mail.Body = new TextPart("html") { Text = email.Body };

        using var smtp = new SmtpClient();
        smtp.Connect(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
        smtp.Authenticate(_settings.Email, _settings.Password);
        smtp.Send(mail);
        smtp.Disconnect(true);
    }
}