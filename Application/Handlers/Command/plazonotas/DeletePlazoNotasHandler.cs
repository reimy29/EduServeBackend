using EduServer_Plataform.Application.Services.Command.PlazoNotas;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Handlers.Command.plazonotas
{
    public class DeletePlazoNotasHandler : IRequestHandler<DeletePlazoNotas, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeletePlazoNotasHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeletePlazoNotas request, CancellationToken cancellationToken)
        {
            var plazonotas = (PlazoNotas)_httpContextAccessor.HttpContext.Items["PlazoNotas"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            plazonotas.EliminadoEn = DateTime.Now;
            plazonotas.EliminadoPor = userNameSesion;
            plazonotas.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
