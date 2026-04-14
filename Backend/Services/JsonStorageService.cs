namespace Backend.Services;

using System.Text.Json;
using Backend.Entities;

public class JsonStorageService : IJsonStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public JsonStorageService(IConfiguration configuration)
    {
        _filePath = configuration.GetValue<string>("DataFilePath")
            ?? Path.Combine(AppContext.BaseDirectory, "Data", "tickets.json");

        var dir = Path.GetDirectoryName(_filePath)!;
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        if (!File.Exists(_filePath))
            File.WriteAllText(_filePath, "[]");
    }

    public async Task<List<Ticket>> LoadTicketsAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Ticket>>(json, _jsonOptions) ?? new List<Ticket>();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveTicketsAsync(List<Ticket> tickets)
    {
        await _lock.WaitAsync();
        try
        {
            var json = JsonSerializer.Serialize(tickets, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally
        {
            _lock.Release();
        }
    }
}
