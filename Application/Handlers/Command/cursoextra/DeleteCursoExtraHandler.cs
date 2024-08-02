using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class DeleteCursoExtraHandler : IRequestHandler<DeleteCursoExtra, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteCursoExtraHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteCursoExtra request, CancellationToken cancellationToken)
        {
            var cursoextra = (CursoExtra)_httpContextAccessor.HttpContext.Items["CursoExtra"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            cursoextra.EliminadoEn = DateTime.Now;
            cursoextra.EliminadoPor = userNameSesion;
            cursoextra.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
