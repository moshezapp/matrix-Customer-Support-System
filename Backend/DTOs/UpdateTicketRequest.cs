namespace Backend.DTOs;

using Backend.Enums;

public record UpdateTicketRequest(
    TicketStatus? Status,
    string? Resolution
);
