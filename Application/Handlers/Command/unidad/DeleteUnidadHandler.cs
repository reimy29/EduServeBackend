using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class DeleteUnidadHandler : IRequestHandler<DeleteUnidad, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteUnidadHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteUnidad request, CancellationToken cancellationToken)
        {
            var unidad = (Unidad)_httpContextAccessor.HttpContext.Items["Unidad"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            unidad.EliminadoEn = DateTime.Now;
            unidad.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            unidad.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
