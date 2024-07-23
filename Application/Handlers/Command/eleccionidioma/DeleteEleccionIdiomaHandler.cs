using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class DeleteEleccionIdiomaHandler : IRequestHandler<DeleteEleccionIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteEleccionIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidioma = (EleccionIdioma)_httpContextAccessor.HttpContext.Items["EleccionIdioma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            eleccionidioma.EliminadoEn = DateTime.Now;
            eleccionidioma.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            eleccionidioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
