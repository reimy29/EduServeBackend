using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class CreateHorarioHandler : IRequestHandler<CreateHorario, HorarioDTO>
    {
        private readonly IHorario _horariorepository;
        private readonly eduserverContext _context;

        public CreateHorarioHandler(IHorario horariorepository, eduserverContext context)
        {
            _horariorepository = horariorepository;
            _context = context;
        }
        public class ValidaHorario : AbstractValidator<CreateHorario>
        {
            public ValidaHorario()
            {
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio, no se puede enviar un campo vacío");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Ingrese la fecha de salidad, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDia).NotEmpty().WithMessage("Ingrese el dia, no se puede enviar un campo vacio");
                
            }
        }
        private async Task<bool> HoraInicioExiste(TimeSpan horainicio, CancellationToken cancellationToken)
        {
            return await _context.Horario
                .AnyAsync(i => i.HoraInicio == horainicio && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> HoraFinExiste(TimeSpan horafin, CancellationToken cancellationToken)
        {
            return await _context.Horario
                .AnyAsync(i => i.HoraFin == horafin && i.Habilitado == true, cancellationToken);
        }

        public async Task<HorarioDTO> Handle(CreateHorario request, CancellationToken cancellationToken)
        {
            /*if (await HoraInicioExiste(request.HoraInicio, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La hora de inicio ya existe" });
            }

            if (await HoraFinExiste(request.HoraFin, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La fecha de salida ya existe" });
            }*/

            var horarioData = new HorarioDTO
            {
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin,
                IdDia = request.IdDia
            };

            var nuevoHorario = await _horariorepository.RegisterHorario(horarioData, cancellationToken);

            if (nuevoHorario == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del horario, verifique que los datos enviados sean validos" });
            }
            return nuevoHorario;
        }

    }
}
