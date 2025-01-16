using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Handlers.Command.tipoasistencia
{
    public class DeleteTipoAsistenciaHandler : IRequestHandler<DeleteTipoAsistencia, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteTipoAsistenciaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteTipoAsistencia request, CancellationToken cancellationToken)
        {
            var tipoasistencia = (TipoAsistencia)_httpContextAccessor.HttpContext.Items["TipoAsistencia"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            tipoasistencia.EliminadoEn = DateTime.Now;
            tipoasistencia.EliminadoPor = userNameSesion;
            tipoasistencia.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
