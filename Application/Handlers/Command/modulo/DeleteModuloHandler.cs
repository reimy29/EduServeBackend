using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using EduServer_Plataform.Models;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class DeleteModuloHandler : IRequestHandler<DeleteModulo, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteModuloHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteModulo request, CancellationToken cancellationToken)
        {
            var idioma = (Modulo)_httpContextAccessor.HttpContext.Items["Modulo"];

            idioma.EliminadoEn = DateTime.Now;
            idioma.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            idioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
