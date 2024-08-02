using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class DeleteCursoExtraProgramaHandler : IRequestHandler<DeleteCursoExtraPrograma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteCursoExtraProgramaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteCursoExtraPrograma request, CancellationToken cancellationToken)
        {
            var cursoextraprograma = (CursoExtraPrograma)_httpContextAccessor.HttpContext.Items["CursoExtraPrograma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            cursoextraprograma.EliminadoEn = DateTime.Now;
            cursoextraprograma.EliminadoPor = userNameSesion;
            cursoextraprograma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
