using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class DeleteAsistenciaHandler : IRequestHandler<DeleteAsistencia, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteAsistenciaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteAsistencia request, CancellationToken cancellationToken)
        {
            var asistencia = (Asistencia)_httpContextAccessor.HttpContext.Items["Asistencia"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            asistencia.EliminadoEn = DateTime.Now;
            asistencia.EliminadoPor = userNameSesion;
            asistencia.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
