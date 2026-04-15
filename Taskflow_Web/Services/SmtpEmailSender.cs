using System.Net;
using System.Net.Mail;

namespace Taskflow_Web.Services;

/// <summary>
/// E-mailservice voor Identity (bevestigingsmail). SMTP-wachtwoord uitsluitend via User Secrets / omgevingsvariabele — nooit in broncode of appsettings in repo.
/// </summary>
public class SmtpEmailSender : ITaskflowEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var host = _configuration["Smtp:Host"];
        var password = _configuration["Smtp:Password"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning(
                "E-mail niet verzonden (SMTP niet geconfigureerd of wachtwoord ontbreekt). Bestemming={Email} Onderwerp={Subject}. " +
                "Stel User Secrets in: Smtp:Host, Smtp:Port, Smtp:User, Smtp:Password, Smtp:From.",
                email, subject);
            return;
        }

        var port = int.TryParse(_configuration["Smtp:Port"], out var p) ? p : 587;
        var user = _configuration["Smtp:User"] ?? "";
        var from = _configuration["Smtp:From"] ?? user;

        try
        {
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(user, password)
            };
            using var message = new MailMessage(from, email, subject, htmlMessage) { IsBodyHtml = true };
            await client.SendMailAsync(message);
            _logger.LogInformation("E-mail verzonden naar {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-mail verzenden mislukt naar {Email}", email);
            throw;
        }
    }
}
