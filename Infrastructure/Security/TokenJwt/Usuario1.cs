using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt
{
    public class Usuario1 : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
