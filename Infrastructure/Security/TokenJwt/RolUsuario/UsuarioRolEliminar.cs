using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.RolUsuario
{
    public class UsuarioRolEliminar
    {
        public class DeleteRolUser : IRequest<Unit>
        {
            public string Username { get; set; }
            public string RolNombre { get; set; }
        }

        public class Validador : AbstractValidator<DeleteRolUser>
        {
            public Validador()
            {
                RuleFor(x => x.Username).NotEmpty();
                RuleFor(x => x.RolNombre).NotEmpty();
            }
        }

        public class Manejador : IRequestHandler<DeleteRolUser, Unit>
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly RoleManager<IdentityRole> _rolManager;

            public Manejador(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> rolManager)
            {
                _userManager = userManager;
                _rolManager = rolManager;
            }


            public async Task<Unit> Handle(DeleteRolUser request, CancellationToken cancellationToken)
            {

                var role = await _rolManager.FindByNameAsync(request.RolNombre);

                if (role == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El rol no existe" });
                }
                var usuarioIden = await _userManager.FindByNameAsync(request.Username);

                if (usuarioIden == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El Usuario no existe" });
                }

                var resultado = await _userManager.RemoveFromRoleAsync(usuarioIden, request.RolNombre);

                if (resultado.Succeeded)
                {
                    return Unit.Value;
                }
                
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha logrado eliminar el rol, intente nuevamente" });

            }
        }
    }
}
