namespace Backend.Auth;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public interface IAuthService
{
    LoginResponse? Authenticate(LoginRequest request);
}

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public LoginResponse? Authenticate(LoginRequest request)
    {
        var users = _config.GetSection("Auth:Users").GetChildren();
        string? matchedRole = null;

        foreach (var user in users)
        {
            //in prod it should be encrypted and inside DB
            var username = user["Username"];
            var password = user["Password"];
            var role = user["Role"];

            if (username == request.Username && password == request.Password)
            {
                matchedRole = role;
                break;
            }
        }

        if (matchedRole is null)
            return null;

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Auth:JwtSecret"] ?? "ThisIsASecretKeyForDevelopment1234567890!!")
        );
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddHours(8);

        var issuer = _config["Auth:Issuer"] ?? "SupportTicketSystem";
        var audience = _config["Auth:Audience"] ?? "SupportTicketSystem";

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, matchedRole)
            },
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt, matchedRole);
    }
}
