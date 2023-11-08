using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.RolUsuario
{
    public class ListUsuarioRol
    {

        public class Ejecutar : IRequest<List<string>>
        {
            public string Username { get; set; }
        }

        public class Manejador : IRequestHandler<Ejecutar, List<string>>
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly RoleManager<IdentityRole> _rolManager;

            public Manejador(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> rolManager)
            {
                _userManager = userManager;
                _rolManager = rolManager;
            }

            public async Task<List<string>> Handle(Ejecutar request, CancellationToken cancellationToken)
            {
                var usuarioIden = await _userManager.FindByNameAsync(request.Username);

                if (usuarioIden == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El usuario no existe" });
                }

                var resultado = await _userManager.GetRolesAsync(usuarioIden);

                return resultado.ToList();

            }
        }
    }
}
