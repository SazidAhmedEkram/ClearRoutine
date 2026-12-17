using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ClearRoutine.BAL.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;

    public JwtTokenService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string GenerateToken(Guid userId, string fullName, string email)
    {
        // 1. Create the claims. (Information)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, fullName),
            new Claim(ClaimTypes.Email, email)
        };

        // 2. Convert the secret key into bytes.
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key));

        // 3. Create signing credentials.
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        // 4. Set the token expiration time.
        var expiresAt = DateTime.UtcNow.AddMinutes(
            _jwtSettings.ExpiresInMinutes);

        // 5. Create the JWT token.
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        // 6. Convert the token into a string.
        return new JwtSecurityTokenHandler().WriteToken(token);

    }
    
    
}