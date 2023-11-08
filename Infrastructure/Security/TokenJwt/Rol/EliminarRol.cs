using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Rol
{
    public class EliminarRol
    {
        public class Eliminar : IRequest<Unit>
        {
            public string Nombre { get; set; }
        }

        public class ValidaEjecuta : AbstractValidator<Eliminar>
        {
            public ValidaEjecuta()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre del rol no debe estar vacio");
            }
        }

        public class Manejador : IRequestHandler<Eliminar, Unit>
        {
            private readonly RoleManager<IdentityRole> _rolManager;
            public Manejador(RoleManager<IdentityRole> rolManager)
            {
                _rolManager = rolManager;
            }


            public async Task<Unit> Handle(Eliminar request, CancellationToken cancellationToken)
            {
                var role = await _rolManager.FindByNameAsync(request.Nombre);

                if (role == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe el rol ingresado" });
                }

                var rolDeleted = await _rolManager.DeleteAsync(role);

                if (rolDeleted.Succeeded)
                {
                    return Unit.Value;
                }
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha logrado eliminar el Rol" });

            }
        }
    }
}
