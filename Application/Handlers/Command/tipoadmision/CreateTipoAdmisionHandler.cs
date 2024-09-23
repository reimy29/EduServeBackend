using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class CreateTipoAdmisionHandler : IRequestHandler<CreateTipoAdmision, TipoAdmisionDTO>
    {
        private readonly ITipoAdmision _tipoadmisionrepository;
        private readonly eduserverContext _context;

        public CreateTipoAdmisionHandler(ITipoAdmision tipoadmisionrepository, eduserverContext context)
        {
            _tipoadmisionrepository = tipoadmisionrepository;
            _context = context;
        }

        public class ValidaTipoAdmision : AbstractValidator<CreateTipoAdmision>
        {
            public ValidaTipoAdmision()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.TipoAdmision
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        public async Task<TipoAdmisionDTO> Handle(CreateTipoAdmision request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de admision ya existe" });
            }

            var tipoadmisionData = new TipoAdmisionDTO
            {
                Nombre = request.Nombre.Trim()
            };

            var nuevoTipoAdmision = await _tipoadmisionrepository.RegisterTipoAdmision(tipoadmisionData, cancellationToken);

            if (nuevoTipoAdmision == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del tipo de admision, verifique que los datos enviados sean validos" });
            }
            return nuevoTipoAdmision;
        }
    }
}
