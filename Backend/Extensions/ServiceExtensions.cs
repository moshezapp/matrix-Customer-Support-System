namespace Backend.Extensions;

using Backend.Auth;
using Backend.Services;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        //using Scoped for: security and avoid share state across requests, avoids concurrency issues
        services.AddScoped<IJsonStorageService, JsonStorageService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAiSummaryService, AiSummaryService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
