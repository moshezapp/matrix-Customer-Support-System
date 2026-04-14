namespace Backend.Services;

using Backend.DTOs;
using Backend.Entities;
using Backend.Enums;

public class TicketService : ITicketService
{
    private readonly IJsonStorageService _storage;
    private readonly IEmailService _emailService;
    private readonly IAiSummaryService _aiSummaryService;
    private readonly ILogger<TicketService> _logger;

    public TicketService(IJsonStorageService storage, IEmailService emailService, IAiSummaryService aiSummaryService, ILogger<TicketService> logger)
    {
        _storage = storage;
        _emailService = emailService;
        _aiSummaryService = aiSummaryService;
        _logger = logger;
    }

    public async Task<List<TicketResponse>> GetAllTicketsAsync(TicketStatus? statusFilter, string? searchTerm)
    {
        var tickets = await _storage.LoadTicketsAsync();

        if (statusFilter.HasValue)
            tickets = tickets.Where(t => t.Status == statusFilter.Value).ToList();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            tickets = tickets.Where(t =>
                t.FullName.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term) ||
                t.Email.ToLower().Contains(term)
            ).ToList();
        }

        return tickets.OrderByDescending(t => t.CreatedAt)
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<TicketResponse?> GetTicketByIdAsync(Guid id)
    {
        var tickets = await _storage.LoadTicketsAsync();
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        return ticket is null ? null : MapToResponse(ticket);
    }

    public async Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request)
    {
        var tickets = await _storage.LoadTicketsAsync();

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            Description = request.Description,
            ImagePath = request.ImagePath,
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        try
        {
            ticket.Summary = await _aiSummaryService.GenerateSummaryAsync(ticket.Description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI summary for ticket {TicketId}", ticket.Id);
        }

        tickets.Add(ticket);
        await _storage.SaveTicketsAsync(tickets);

        // Fire-and-forget email notification
        _ = Task.Run(async () =>
        {
            try { await _emailService.SendTicketCreatedAsync(ticket.Email, ticket.FullName, ticket.Id); }
            catch (Exception ex) { _logger.LogError(ex, "Failed to send ticket created email for {TicketId}", ticket.Id); }
        });

        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> UpdateTicketAsync(Guid id, UpdateTicketRequest request)
    {
        var tickets = await _storage.LoadTicketsAsync();
        var ticket = tickets.FirstOrDefault(t => t.Id == id);

        if (ticket is null) return null;

        var statusChanged = request.Status.HasValue && request.Status.Value != ticket.Status;
        var resolutionChanged = request.Resolution is not null && request.Resolution != ticket.Resolution;

        if (request.Status.HasValue)
            ticket.Status = request.Status.Value;

        if (request.Resolution is not null)
            ticket.Resolution = request.Resolution;

        ticket.UpdatedAt = DateTime.UtcNow;
        await _storage.SaveTicketsAsync(tickets);

        // Fire-and-forget email notifications
        _ = Task.Run(async () =>
        {
            try
            {
                if (statusChanged)
                    await _emailService.SendStatusChangedAsync(ticket.Email, ticket.FullName, ticket.Id, ticket.Status.ToString());
                if (resolutionChanged)
                    await _emailService.SendResolutionUpdatedAsync(ticket.Email, ticket.FullName, ticket.Id, ticket.Resolution!);
            }
            catch (Exception ex) { _logger.LogError(ex, "Failed to send update email for {TicketId}", ticket.Id); }
        });

        return MapToResponse(ticket);
    }

    private static TicketResponse MapToResponse(Ticket t) => new(
        t.Id, t.FullName, t.Email, t.Description, t.Summary,
        t.Status, t.Resolution, t.ImagePath, t.CreatedAt, t.UpdatedAt
    );
}
