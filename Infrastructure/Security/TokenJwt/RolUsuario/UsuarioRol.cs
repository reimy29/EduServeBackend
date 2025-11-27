using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.RolUsuario
{
    public class UsuarioRol
    {
        public class AddROl : IRequest<Unit>
        {
            public string Username { get; set; }
            public string RolNombre { get; set; }

        }

        public class Validador : AbstractValidator<AddROl>
        {
            public Validador()
            {
                RuleFor(x => x.Username).NotEmpty().WithMessage("El campo usuario no debe estar vacio");
                RuleFor(x => x.RolNombre).NotEmpty().WithMessage("El campo rol no debe estar vacio");
            }
        }

        public class Manejador : IRequestHandler<AddROl, Unit>
        {
            private readonly UserManager<UserValidate> _userManager;
            private readonly RoleManager<IdentityRole> _rolManager;

            public Manejador(UserManager<UserValidate> userManager, RoleManager<IdentityRole> rolManager)
            {
                _userManager = userManager;
                _rolManager = rolManager;
            }

            public async Task<Unit> Handle(AddROl request, CancellationToken cancellationToken)
            {
                var rol = await _rolManager.FindByNameAsync(request.RolNombre);

                if (rol == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El rol no existe" });
                }

                var usuarioIden = await _userManager.FindByNameAsync(request.Username);

                if (usuarioIden == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El Usuario no existe" });
                }

                // 🔥 VALIDACIÓN NUEVA → evita duplicidad
                var rolesUsuario = await _userManager.GetRolesAsync(usuarioIden);

                if (rolesUsuario.Contains(request.RolNombre))
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        info = "El usuario ya tiene asignado este rol",
                        response = false
                    });
                }

                // 🔥 Si no existe, recién asignamos
                var resultado = await _userManager.AddToRoleAsync(usuarioIden, request.RolNombre);

                if (resultado.Succeeded)
                {
                    return Unit.Value;
                }

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo agregar el rol al usuario" });
            }
        }
    }
}
