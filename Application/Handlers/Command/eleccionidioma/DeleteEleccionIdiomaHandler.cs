using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class DeleteEleccionIdiomaHandler : IRequestHandler<DeleteEleccionIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteEleccionIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidioma = (EleccionIdioma)_httpContextAccessor.HttpContext.Items["EleccionIdioma"];

            eleccionidioma.EliminadoEn = DateTime.Now;
            eleccionidioma.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            eleccionidioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
