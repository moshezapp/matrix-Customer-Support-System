namespace Backend.Auth;

public record LoginResponse(string Token, DateTime ExpiresAt, string Role);
