namespace Backend.Endpoints;

using Backend.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/login", (IAuthService authService, LoginRequest request) =>
        {
            var result = authService.Authenticate(request);
            return result is null ? Results.Unauthorized() : Results.Ok(result);
        })
        .WithName("Login")
        .WithOpenApi();
    }
}
