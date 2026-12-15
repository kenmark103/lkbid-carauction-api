using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace LeakeyBid.Infrastructure.Security;

public sealed class JwtTokenIssuer(IConfiguration configuration) : IAccessTokenIssuer
{
    public string Issue(Guid bidderId)
    {
        var rawKey = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is required.");
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(rawKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(claims: new[] { new Claim("sub", bidderId.ToString()), new Claim("actor_type", "bidder") }, expires: DateTime.UtcNow.AddMinutes(15), signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
