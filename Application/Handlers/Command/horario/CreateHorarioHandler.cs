using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class CreateHorarioHandler : IRequestHandler<CreateHorario, Guid>
    {
        private readonly IHorario _horariorepository;

        public CreateHorarioHandler(IHorario horariorepository)
        {
            _horariorepository = horariorepository;
        }
        public class ValidaHorario : AbstractValidator<CreateHorario>
        {
            public ValidaHorario()
            {
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Ingrese la hora de inicio, no se puede envia un campo vacio");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Ingrese la fecha de salidad, no se puede enviar un campo vacio");
                RuleFor(x => x.NroAula).NotEmpty().WithMessage("Ingrese el numero de aula, no se puede enviar un campo vacio");
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Ingrese el grupo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDia).NotEmpty().WithMessage("Ingrese el dia, no se puede enviar un campo vacio");
                
            }
        }
        public async Task<Guid> Handle(CreateHorario request, CancellationToken cancellationToken)
        {

            var horario = new HorarioDTO
            {
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin,
                NroAula = request.NroAula,
                IdGrupo = request.IdGrupo,
                IdDia = request.IdDia
            };

            var resultado = await _horariorepository.RegisterHorario(horario, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los horarios, verifique que los datos enviados sean validos" });
        }

    }
}
