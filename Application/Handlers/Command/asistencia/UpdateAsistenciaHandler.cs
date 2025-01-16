using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class UpdateAsistenciaHandler : IRequestHandler<UpdateAsistencia, AsistenciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateAsistenciaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaAsistencia : AbstractValidator<UpdateAsistencia>
        {
            public ValidaAsistencia()
            {
                RuleFor(x => x.FechaAsistencia)
                   .NotEmpty().WithMessage("Ingrese la fecha de asistencia, no se puede enviar un campo vacío");

                RuleFor(x => x.IdTipoAsistencia)
                    .NotEmpty().WithMessage("Ingrese el tipo de asistencia, no se puede enviar un campo vacío");
                RuleFor(x => x.IdRegistro)
                    .NotEmpty().WithMessage("Ingrese el registro, no se puede enviar un campo vacío");
            }
        }
        public async Task<AsistenciaDTO> Handle(UpdateAsistencia request, CancellationToken cancellationToken)
        {

            var asistencia = (Asistencia)_httpContextAccessor.HttpContext.Items["Asistencia"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            asistencia.FechaAsistencia = request.FechaAsistencia ?? asistencia.FechaAsistencia;
            asistencia.IdTipoAsistencia = request.IdTipoAsistencia ?? asistencia.IdTipoAsistencia;
            asistencia.IdRegistro = request.IdRegistro ?? asistencia.IdRegistro;
            asistencia.ActualizadoEn = DateTime.Now;
            asistencia.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var asistenciaActualizado = _mapper.Map<AsistenciaDTO>(asistencia);
            return asistenciaActualizado;

        }
    }
}
