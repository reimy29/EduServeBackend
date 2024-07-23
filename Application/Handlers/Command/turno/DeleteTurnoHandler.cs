using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class DeleteTurnoHandler : IRequestHandler<DeleteTurno, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteTurnoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteTurno request, CancellationToken cancellationToken)
        {
            var turno = (Turno)_httpContextAccessor.HttpContext.Items["Turno"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            turno.EliminadoEn = DateTime.Now;
            turno.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            turno.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
