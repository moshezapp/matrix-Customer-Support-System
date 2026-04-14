namespace Backend.Endpoints;

using Backend.DTOs;
using Backend.Enums;
using Backend.Services;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tickets")
            .RequireAuthorization()
            .WithTags("Tickets");

        group.MapGet("/", async (ITicketService service, TicketStatus? status, string? search) =>
        {
            var tickets = await service.GetAllTicketsAsync(status, search);
            return Results.Ok(tickets);
        })
        .WithName("GetAllTickets")
        .WithOpenApi();

        group.MapGet("/{id:guid}", async (ITicketService service, Guid id) =>
        {
            var ticket = await service.GetTicketByIdAsync(id);
            return ticket is null ? Results.NotFound() : Results.Ok(ticket);
        })
        .WithName("GetTicketById")
        .WithOpenApi();

        group.MapPost("/", async (ITicketService service, CreateTicketRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Description))
                return Results.BadRequest("FullName, Email, and Description are required.");

            var ticket = await service.CreateTicketAsync(request);
            return Results.Created($"/api/tickets/{ticket.Id}", ticket);
        })
        .WithName("CreateTicket")
        .WithOpenApi();

        group.MapPost("/with-image", async (ITicketService service, HttpRequest request) =>
        {
            var form = await request.ReadFormAsync();
            var fullName = form["fullName"].ToString();
            var email = form["email"].ToString();
            var description = form["description"].ToString();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(description))
                return Results.BadRequest("FullName, Email, and Description are required.");

            string? imagePath = null;
            var file = form.Files.GetFile("image");
            if (file is not null && file.Length > 0)
            {
                var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsDir);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);
                imagePath = $"/uploads/{fileName}";
            }

            var ticketRequest = new CreateTicketRequest(fullName, email, description, imagePath);
            var ticket = await service.CreateTicketAsync(ticketRequest);
            return Results.Created($"/api/tickets/{ticket.Id}", ticket);
        })
        .WithName("CreateTicketWithImage")
        .WithOpenApi();

        group.MapPut("/{id:guid}", async (ITicketService service, Guid id, UpdateTicketRequest request) =>
        {
            var ticket = await service.UpdateTicketAsync(id, request);
            return ticket is null ? Results.NotFound() : Results.Ok(ticket);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"))
        .WithName("UpdateTicket")
        .WithOpenApi();
    }
}
