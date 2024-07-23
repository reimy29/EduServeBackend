using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Domain.Models;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class UpdateHorarioHandler : IRequestHandler<UpdateHorario, HorarioDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateHorarioHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaHorario : AbstractValidator<UpdateHorario>
        {
            public ValidaHorario()
            {
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio, no se puede enviar un campo vacío");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Ingrese la fecha de salidad, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDia).NotEmpty().WithMessage("Ingrese el dia, no se puede enviar un campo vacio");

            }
        }
        /*private async Task<bool> HoraInicioExiste(TimeSpan? horainicio, CancellationToken cancellationToken)
        {
            return await _context.Horario
                .AnyAsync(i => i.HoraInicio == horainicio && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> HoraFinExiste(TimeSpan? horafin, CancellationToken cancellationToken)
        {
            return await _context.Horario
                .AnyAsync(i => i.HoraFin == horafin && i.Habilitado == true, cancellationToken);
        }*/
        public async Task<HorarioDTO> Handle(UpdateHorario request, CancellationToken cancellationToken)
        {
            var horario = (Horario)_httpContextAccessor.HttpContext.Items["Horario"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            /*if (await HoraInicioExiste(request.HoraInicio, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La fecha de inicio ya existe" });
            }

            if (await HoraFinExiste(request.HoraFin, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La fecha de salida ya existe" });
            }*/

            horario.HoraInicio = request.HoraInicio ?? horario.HoraInicio;
            horario.HoraFin = request.HoraFin ?? horario.HoraFin;
            horario.IdDia = request.IdDia ?? horario.IdDia;
            horario.ActualizadoEn = DateTime.Now;
            horario.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var horarioActualizado = _mapper.Map<HorarioDTO>(horario);
            return horarioActualizado;
        }
    }
}
