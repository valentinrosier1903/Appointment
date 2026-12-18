using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Appointment.Service.DTOs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Appointment.API.Infrastructure
{
    public interface ITokenService
    {
        AuthResponse CreateToken(AuthUserDto user);
    }

    public class TokenService : ITokenService
    {
        private readonly JwtOptions _options;

        public TokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public AuthResponse CreateToken(AuthUserDto user)
        {
            // JwtBearer doğrulaması sistem saatini kullandığı için token da sistem saatiyle üretilir.
            var now = DateTime.UtcNow;
            var expires = now.AddDays(_options.ExpiresInDays);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimsPrincipalExtensions.AccountClaim, user.AccountId.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(_options.Issuer, _options.Audience, claims, now, expires, credentials);

            return new AuthResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expires,
                User = user
            };
        }
    }
}
