namespace Backend.Services;

using Backend.Entities;

public interface IJsonStorageService
{
    Task<List<Ticket>> LoadTicketsAsync();
    Task SaveTicketsAsync(List<Ticket> tickets);
}
