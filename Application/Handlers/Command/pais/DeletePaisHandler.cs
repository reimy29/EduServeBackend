using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class DeletePaisHandler : IRequestHandler<DeletePais, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeletePaisHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeletePais request, CancellationToken cancellationToken)
        {
            var pais = (Pais)_httpContextAccessor.HttpContext.Items["Pais"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario Desconocido";

            pais.EliminadoEn = DateTime.Now;
            pais.EliminadoPor = userNameSesion;
            pais.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
                
        }
    }
}
