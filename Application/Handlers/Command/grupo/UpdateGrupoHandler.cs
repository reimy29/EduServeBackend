using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class UpdateGrupoHandler : IRequestHandler<UpdateGrupo, GrupoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UpdateGrupoHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public class ValidaGrupo : AbstractValidator<UpdateGrupo>
        {
            public ValidaGrupo()
            {
                //RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                //RuleFor(x => x.Cupos).NotEmpty().WithMessage("Ingrese los cupos, no se puede enviar un campo vacio");
                //RuleFor(x => x.CuentaZoom).NotEmpty().WithMessage("Ingrese una cuenta de zoom, no se puede enviar un campo vacio");
                //RuleFor(x => x.ContrasenaZoom).NotEmpty().WithMessage("Ingrese la contraseña, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el docente, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModalidad).NotEmpty().WithMessage("Ingrese la modalidad, no se puede enviar un campo vacio");
            }
        }
        public async Task<GrupoDTO> Handle(UpdateGrupo request, CancellationToken cancellationToken)
        {
            var grupo = (Grupo)_httpContextAccessor.HttpContext.Items["Grupo"];

            grupo.Nombre = request.Nombre ?? grupo.Nombre;
            grupo.NombreAntGrupo = request.NombreAntGrupo ?? grupo.NombreAntGrupo;
            grupo.Cupos = request.Cupos ?? grupo.Cupos;
            grupo.CuentaZoom = request.CuentaZoom ?? grupo.CuentaZoom;
            grupo.ContrasenaZoom = request.ContrasenaZoom ?? grupo.ContrasenaZoom;
            grupo.NombreAuxiliar = request.NombreAuxiliar ?? grupo.NombreAuxiliar;
            grupo.CelularAuxiliar = request.CelularAuxiliar ?? grupo.CelularAuxiliar;
            grupo.FechaInicio = request.FechaInicio ?? grupo.FechaInicio;
            grupo.FechaFin = request.FechaFin ?? grupo.FechaFin;
            grupo.IdTurno = request.IdTurno ?? grupo.IdTurno;
            grupo.IdDocente = request.IdDocente ?? grupo.IdDocente;
            grupo.IdModulo = request.IdModulo ?? grupo.IdModulo;
            grupo.IdModalidad = request.IdModalidad ?? grupo.IdModalidad;
            grupo.ActualizadoEn = DateTime.Now;
            grupo.ActualizadoPor = "hola, yo luis lo actulize";

            await _context.SaveChangesAsync(cancellationToken);

            var grupoActualizado = _mapper.Map<GrupoDTO>(grupo);
            if (grupoActualizado == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se actualizaron los datos del grupo, verifique que los datos enviados sean validos" });
            }
            return grupoActualizado;
        }
    }
}
