using AutoMapper;
using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class UpdateCursoExtraProgramaHandler : IRequestHandler<UpdateCursoExtraPrograma, CursoExtraProgramaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateCursoExtraProgramaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<CursoExtraProgramaDTO> Handle(UpdateCursoExtraPrograma request, CancellationToken cancellationToken)
        {
            var cursoextraprograma = (CursoExtraPrograma)_httpContextAccessor.HttpContext.Items["CursoExtraPrograma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            cursoextraprograma.IdCursoExtra = request.IdCursoExtra ?? cursoextraprograma.IdCursoExtra;
            cursoextraprograma.IdPrograma = request.IdPrograma ?? cursoextraprograma.IdPrograma;
            cursoextraprograma.ActualizadoEn = DateTime.Now;
            cursoextraprograma.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var cursoextraprogramaActualizado = _mapper.Map<CursoExtraProgramaDTO>(cursoextraprograma);
            return cursoextraprogramaActualizado;
        }
    }
}
