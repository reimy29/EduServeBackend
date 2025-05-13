using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.TokenSecurity
{
    public class JwtGenerator : IJWTGenerator
    {
        public string Creartoken(UserValidate user, List<string>? roles)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id), // ID como string
                new Claim("UserId", user.Id), // Claim adicional
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? "")
            };

            /*var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.UserName)
            };*/

            if (roles != null)
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Trim().ToUpper())); // Asegura formato consistente
                }
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Mi palabra secreta"));

            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var fecha = DateTime.MinValue;

            var jwtDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddHours(8),
                NotBefore = DateTime.Now,
                SigningCredentials = credential
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(jwtDescription);

            return tokenHandler.WriteToken(token);
        }
    }
}
