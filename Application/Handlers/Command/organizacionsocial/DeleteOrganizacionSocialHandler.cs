using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class DeleteOrganizacionSocialHandler : IRequestHandler<DeleteOrganizacionSocial, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteOrganizacionSocialHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteOrganizacionSocial request, CancellationToken cancellationToken)
        {
            var organizacionsocial = (OrganizacionSocial)_httpContextAccessor.HttpContext.Items["OrganizacionSocial"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            organizacionsocial.EliminadoEn = DateTime.Now;
            organizacionsocial.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            organizacionsocial.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
