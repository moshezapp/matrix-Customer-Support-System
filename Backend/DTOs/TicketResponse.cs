namespace Backend.DTOs;

using Backend.Enums;

public record TicketResponse(
    Guid Id,
    string FullName,
    string Email,
    string Description,
    string? Summary,
    TicketStatus Status,
    string? Resolution,
    string? ImagePath,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
