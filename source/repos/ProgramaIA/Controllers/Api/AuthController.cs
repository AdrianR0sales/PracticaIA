using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProgramaIA.DTOs.Auth;
using ProgramaIA.Models;

namespace ProgramaIA.Controllers.Api;

[ApiController, Route("api/auth")]
public class AuthController(UserManager<Users> userManager, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password)) return Unauthorized();
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName)
        };
        claims.AddRange((await userManager.GetRolesAsync(user)).Select(role => new Claim(ClaimTypes.Role, role)));
        var expires = DateTime.UtcNow.AddMinutes(configuration.GetValue("Jwt:ExpiresMinutes", 60));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "development-only-key-change-with-user-secrets-32-chars"));
        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"] ?? "ProgramaIA",
            configuration["Jwt:Audience"] ?? "ProgramaIA.Api",
            claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return Ok(new LoginResponse { AccessToken = new JwtSecurityTokenHandler().WriteToken(token), ExpiresAtUtc = expires });
    }
}
