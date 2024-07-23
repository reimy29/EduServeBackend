using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class DeleteProgramaHandler : IRequestHandler<DeletePrograma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteProgramaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeletePrograma request, CancellationToken cancellationToken)
        {
            var programa = (Programa)_httpContextAccessor.HttpContext.Items["Programa"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            programa.EliminadoEn = DateTime.Now;
            programa.EliminadoPor = userNameSesion; //despues se cambio por user en sesion
            programa.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
