using AutoMapper;
using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.tipoasistencia
{
    public class UpdateTipoAsistenciaHandler : IRequestHandler<UpdateTipoAsistencia, TipoAsistenciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateTipoAsistenciaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaTipoAsistencia : AbstractValidator<UpdateTipoAsistencia>
        {
            public ValidaTipoAsistencia()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío");

                RuleFor(x => x.Sigla)
                    .NotEmpty().WithMessage("Ingrese su sigla, no se puede enviar un campo vacío");
            }
        }
        public async Task<TipoAsistenciaDTO> Handle(UpdateTipoAsistencia request, CancellationToken cancellationToken)
        {

            var tipoasistencia = (TipoAsistencia)_httpContextAccessor.HttpContext.Items["TipoAsistencia"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            tipoasistencia.Nombre = request.Nombre ?? tipoasistencia.Nombre;
            tipoasistencia.Sigla = request.Sigla ?? tipoasistencia.Sigla;
            tipoasistencia.ActualizadoEn = DateTime.Now;
            tipoasistencia.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var tipoasistenciaActualizado = _mapper.Map<TipoAsistenciaDTO>(tipoasistencia);
            return tipoasistenciaActualizado;

        }
    }
}
