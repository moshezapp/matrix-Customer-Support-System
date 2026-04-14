namespace Backend.Services;

using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendTicketCreatedAsync(string toEmail, string fullName, Guid ticketId)
    {
        var subject = $"Ticket #{ticketId.ToString()[..8]} Created";
        var body = $"Hello {fullName},\n\nYour support ticket has been created successfully.\nTicket ID: {ticketId}\n\nWe will get back to you shortly.\n\nBest regards,\nSupport Team";
        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendStatusChangedAsync(string toEmail, string fullName, Guid ticketId, string newStatus)
    {
        var subject = $"Ticket #{ticketId.ToString()[..8]} Status Updated";
        var body = $"Hello {fullName},\n\nYour support ticket status has been updated to: {newStatus}\nTicket ID: {ticketId}\n\nBest regards,\nSupport Team";
        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendResolutionUpdatedAsync(string toEmail, string fullName, Guid ticketId, string resolution)
    {
        var subject = $"Ticket #{ticketId.ToString()[..8]} Resolution Updated";
        var body = $"Hello {fullName},\n\nA resolution has been added to your support ticket.\nTicket ID: {ticketId}\nResolution: {resolution}\n\nBest regards,\nSupport Team";
        await SendEmailAsync(toEmail, subject, body);
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        var smtpHost = _config["Email:SmtpHost"];
        var smtpPort = _config.GetValue<int>("Email:SmtpPort", 587);
        var smtpUser = _config["Email:SmtpUser"];
        var smtpPass = _config["Email:SmtpPass"];
        var fromEmail = _config["Email:FromAddress"] ?? "support@example.com";

        if (string.IsNullOrEmpty(smtpHost))
        {
            _logger.LogWarning("SMTP not configured. Email would have been sent to {To}: {Subject}", to, subject);
            _logger.LogInformation("Email body:\n{Body}", body);
            return;
        }

        using var client = new SmtpClient(smtpHost, smtpPort)
        {
            Credentials = new NetworkCredential(smtpUser, smtpPass),
            EnableSsl = true
        };
        var message = new MailMessage(fromEmail, to, subject, body);
        await client.SendMailAsync(message);
        _logger.LogInformation("Email sent to {To}: {Subject}", to, subject);
    }
}
