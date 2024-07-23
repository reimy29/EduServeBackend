using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class UpdateInscripcionHandler : IRequestHandler<UpdateInscripcion, InscripcionDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateInscripcionHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<InscripcionDTO> Handle(UpdateInscripcion request, CancellationToken cancellationToken)
        {
            var inscripcion = await _context.Inscripcion.FindAsync(request.IdInscripcion);
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (inscripcion == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la inscripcion seleccionada" });
            }
                     
            inscripcion.Descripcion = request.Descripcion ?? inscripcion.Descripcion;
            inscripcion.IdPrograma = request.IdPrograma ?? inscripcion.IdPrograma;
            inscripcion.IdEstudiante = request.IdEstudiante ?? inscripcion.IdEstudiante;
            inscripcion.IdCursoExtra = request.IdCursoExtra ?? inscripcion.IdCursoExtra;
            inscripcion.ActualizadoEn = DateTime.Now;
            inscripcion.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var inscripcionActualizado = _mapper.Map<InscripcionDTO>(inscripcion);
            return inscripcionActualizado;
        }
    }
}
