using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ExpenseTracker.API.Data;
using ExpenseTracker.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.API.Services
{
    public class GenerateJwt
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly IConfiguration _iConfiguration;
        public GenerateJwt(UserManager<AppUser> _UserManager, IConfiguration _iConfiguration)
        {
            this._UserManager = _UserManager;
            this._iConfiguration = _iConfiguration;
        }
        public async Task<string> Create(AppUser user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_iConfiguration["JWT:Key"] ?? string.Empty) );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var roles = await _UserManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? string.Empty;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Name, user.Name ?? string.Empty),
                new Claim(ClaimTypes.Role, role),   
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            var expiryMinute = _iConfiguration.GetValue<int>("JWT:ExpiryMinute");

            var token = new JwtSecurityToken(
                issuer: _iConfiguration["JWT:Issuer"],
                audience: _iConfiguration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinute),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
        
    }
}