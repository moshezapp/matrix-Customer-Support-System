namespace Backend.Services;

using Backend.DTOs;
using Backend.Enums;

public interface ITicketService
{
    Task<List<TicketResponse>> GetAllTicketsAsync(TicketStatus? statusFilter, string? searchTerm);
    Task<TicketResponse?> GetTicketByIdAsync(Guid id);
    Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request);
    Task<TicketResponse?> UpdateTicketAsync(Guid id, UpdateTicketRequest request);
}
