using AutoMapper;
using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class UpdateCursoExtraHandler : IRequestHandler<UpdateCursoExtra, CursoExtraDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateCursoExtraHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<CursoExtraDTO> Handle(UpdateCursoExtra request, CancellationToken cancellationToken)
        {
            var cursoextra = (CursoExtra)_httpContextAccessor.HttpContext.Items["CursoExtra"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            cursoextra.Nombre = request.Nombre ?? cursoextra.Nombre;
            cursoextra.HoraInicio = request.HoraInicio ?? cursoextra.HoraInicio;
            cursoextra.HoraFin = request.HoraFin ?? cursoextra.HoraFin;
            cursoextra.ActualizadoEn = DateTime.Now;
            cursoextra.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var cursoextraActualizado = _mapper.Map<CursoExtraDTO>(cursoextra);
            return cursoextraActualizado;
        }
    }
}
