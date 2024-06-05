using EduServer_Plataform.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato
{
    public interface IJWTGenerator
    {
        string Creartoken(UserValidate user, List<string>? roles);
    }
}
