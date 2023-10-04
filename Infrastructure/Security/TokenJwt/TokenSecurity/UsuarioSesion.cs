using EduServer_Plataform.Infrastructure.Security.Contrato;
using System.Security.Claims;

namespace EduServer_Plataform.Infrastructure.Security.TokenSecurity
{
    public class UsuarioSesion : IUserSesion
    {
        private readonly IHttpContextAccessor _contextAccessor;
        public UsuarioSesion(IHttpContextAccessor httpContextAccessor)
        {
            _contextAccessor = httpContextAccessor;
        }

        public string ObtenerUsuarioSesion()
        {
            var userName = _contextAccessor.HttpContext?.User?.Claims?
                            .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

            return userName;

        }
    }
}
