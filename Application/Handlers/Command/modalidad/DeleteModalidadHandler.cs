using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class DeleteModalidadHandler : IRequestHandler<DeleteModalidad, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteModalidadHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteModalidad request, CancellationToken cancellationToken)
        {
            var modalidad = (Modalidad)_httpContextAccessor.HttpContext.Items["Modalidad"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            modalidad.EliminadoEn = DateTime.Now;
            modalidad.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            modalidad.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
