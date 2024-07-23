using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class DeleteTipoAdmisionHandler : IRequestHandler<DeleteTipoAdmision, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteTipoAdmisionHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public async Task<IActionResult> Handle(DeleteTipoAdmision request, CancellationToken cancellationToken)
        {
            var tipoadmision = (TipoAdmision)_httpContextAccessor.HttpContext.Items["TipoAdmision"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            tipoadmision.EliminadoEn = DateTime.Now;
            tipoadmision.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            tipoadmision.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
