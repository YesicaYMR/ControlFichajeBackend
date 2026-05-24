using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Catasa.Application.Identity;
using Catasa.Application.Models.Token;
using Catasa.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Catasa.Infrastructure.Services.Auth;

public class AuthService : IAuthService
{

    public JwtSettings _jwtSettings {get;}
    private readonly IHttpContextAccessor _httpContextAccessor;
    public AuthService(IOptions<JwtSettings> jwtSettings, IHttpContextAccessor httpContextAccessor)
    {
        _jwtSettings = jwtSettings.Value;
        _httpContextAccessor = httpContextAccessor;
    }

    public string CreateToken(Empleado empleado, IList<string>? roles)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.NameId, empleado.UserName!),
            new Claim("userId", empleado.Id.ToString()),
            new Claim("email", empleado.Email ?? string.Empty)
        };

        foreach (var role in roles!)
        {
            var claim= new Claim(ClaimTypes.Role, role);
            claims.Add(claim);
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(_jwtSettings.ExpireTime),
            SigningCredentials = creds
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GetSessionUser()
    {
        var userName =_httpContextAccessor.HttpContext!.User?.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        return userName!;
    }
}
