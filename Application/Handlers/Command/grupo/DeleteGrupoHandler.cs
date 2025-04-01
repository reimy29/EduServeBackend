using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class DeleteGrupoHandler : IRequestHandler<DeleteGrupo, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteGrupoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteGrupo request, CancellationToken cancellationToken)
        {
            var grupo = (Grupo)_httpContextAccessor.HttpContext.Items["Grupo"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            grupo.EliminadoEn = DateTime.Now;
            grupo.EliminadoPor = userNameSesion; //despues se cambia por user en sesion
            grupo.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
