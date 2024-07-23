using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class DeleteInscripcionHandler : IRequestHandler<DeleteInscripcion, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteInscripcionHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteInscripcion request, CancellationToken cancellationToken)
        {
            var inscripcion = (Inscripcion)_httpContextAccessor.HttpContext.Items["Inscripcion"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            inscripcion.EliminadoEn = DateTime.Now;
            inscripcion.EliminadoPor = userNameSesion;
            inscripcion.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
