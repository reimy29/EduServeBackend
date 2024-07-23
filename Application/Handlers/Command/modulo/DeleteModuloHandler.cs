using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class DeleteModuloHandler : IRequestHandler<DeleteModulo, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteModuloHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<IActionResult> Handle(DeleteModulo request, CancellationToken cancellationToken)
        {
            var idioma = (Modulo)_httpContextAccessor.HttpContext.Items["Modulo"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            idioma.EliminadoEn = DateTime.Now;
            idioma.EliminadoPor = userNameSesion; //despues se cambia por user en sesion
            idioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
