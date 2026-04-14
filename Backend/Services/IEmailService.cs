namespace Backend.Services;

public interface IEmailService
{
    Task SendTicketCreatedAsync(string toEmail, string fullName, Guid ticketId);
    Task SendStatusChangedAsync(string toEmail, string fullName, Guid ticketId, string newStatus);
    Task SendResolutionUpdatedAsync(string toEmail, string fullName, Guid ticketId, string resolution);
}
