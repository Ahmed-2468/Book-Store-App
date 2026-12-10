using BookStoreApp.Models;
using BookStoreApp.Services.Interfaces;
using BookStoreApp.Settings.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace BookStoreApp.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }


        public (string Token, DateTime ExpiresAt) CreateAccessToken(AppUser user, IList<string> roles)
        {
            var claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}" ?? ""));
            claims.Add(new Claim(ClaimTypes.Email, user.Email ?? ""));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Generate JWT token
            SecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)); // Replace with your secret key
            SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            DateTime expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenMinutes);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );
            return (new JwtSecurityTokenHandler().WriteToken(token), expires);

            // ... rest of the token creation logic
        }

        public string GenerateRefreshToken() =>
      Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}
