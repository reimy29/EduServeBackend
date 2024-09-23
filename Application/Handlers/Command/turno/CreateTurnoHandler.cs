using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class CreateTurnoHandler : IRequestHandler<CreateTurno, TurnoDTO>
    {
        private readonly ITurno _turnorepository;
        private readonly eduserverContext _context;

        public CreateTurnoHandler(ITurno turnorepository, eduserverContext context)
        {
            _turnorepository = turnorepository;
            _context = context;
        }
        public class ValidaTurno : AbstractValidator<CreateTurno>
        {
            public ValidaTurno()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(40).WithMessage("El nombre no puede exceder los 40 caracteres");
            }
        }
        public async Task<TurnoDTO> Handle(CreateTurno request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de turno ya existe" });
            }

            var turno = new TurnoDTO
            {
                Nombre = request.Nombre.Trim()
            };

            var nuevoturno = await _turnorepository.RegisterTurno(turno, cancellationToken);

            if (nuevoturno == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de turno, verifique que los datos enviados sean validos" });
                
            }
            return nuevoturno;
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Turno
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
    }
}
