using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Rol
{
    public class NuevoRol
    {
        public class Crear : IRequest<Unit>
        {
            public string Nombre { get; set; }
        }

        public class ValidaEjecuta : AbstractValidator<Crear>
        {
            public ValidaEjecuta()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("El campo nombre no debe estar vacio");
            }
        }

        public class Manejador : IRequestHandler<Crear, Unit>
        {
            private readonly RoleManager<IdentityRole> _rolManager;
            public Manejador(RoleManager<IdentityRole> rolManager)
            {
                _rolManager = rolManager;
            }


            public async Task<Unit> Handle(Crear request, CancellationToken cancellationToken)
            {
                var rol = await _rolManager.FindByNameAsync(request.Nombre);
                if (rol != null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { info = "El rol ya esta registrado" });
                }

                var result = await _rolManager.CreateAsync(new IdentityRole(request.Nombre));

                if (result.Succeeded)
                {
                    return Unit.Value;
                }
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Ha occurido un error, intente nuevamente" });

            }
        }

    }
}
