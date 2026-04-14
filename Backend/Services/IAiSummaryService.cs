namespace Backend.Services;

public interface IAiSummaryService
{
    Task<string?> GenerateSummaryAsync(string description);
}
