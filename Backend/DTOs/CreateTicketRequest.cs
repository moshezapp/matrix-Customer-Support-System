namespace Backend.DTOs;

public record CreateTicketRequest(
    string FullName,
    string Email,
    string Description,
    string? ImagePath = null
);
