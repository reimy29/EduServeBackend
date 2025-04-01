using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class DeleteDocenteIdiomaHandler : IRequestHandler<DeleteDocenteIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteDocenteIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteDocenteIdioma request, CancellationToken cancellationToken)
        {
            var docenteidioma = (DocenteIdioma)_httpContextAccessor.HttpContext.Items["DocenteIdioma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            docenteidioma.EliminadoEn = DateTime.Now;
            docenteidioma.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            docenteidioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
