using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class CreateTurnoHandler : IRequestHandler<CreateTurno, Guid>
    {
        private readonly ITurno _turnorepository;

        public CreateTurnoHandler(ITurno turnorepository)
        {
            _turnorepository = turnorepository;
        }
        public class ValidaTurno : AbstractValidator<CreateTurno>
        {
            public ValidaTurno()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el turno, no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateTurno request, CancellationToken cancellationToken)
        {

            var turno = new TurnoDTO
            {
                Nombre = request.Nombre
            };

            var resultado = await _turnorepository.RegisterTurno(turno, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los turnos, verifique que los datos enviados sean validos" });
        }
    }
}
