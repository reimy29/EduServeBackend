using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class DeleteNivelHandler : IRequestHandler<DeleteNivel, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteNivelHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteNivel request, CancellationToken cancellationToken)
        {
            var idioma = (Nivel)_httpContextAccessor.HttpContext.Items["Nivel"];

            idioma.EliminadoEn = DateTime.Now;
            idioma.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            idioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
