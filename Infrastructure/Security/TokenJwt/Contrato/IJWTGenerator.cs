using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato
{
    public interface IJWTGenerator
    {
        string Creartoken(IdentityUser user, List<string>? roles);
    }
}
