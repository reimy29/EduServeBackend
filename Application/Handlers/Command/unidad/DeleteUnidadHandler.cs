using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class DeleteUnidadHandler : IRequestHandler<DeleteUnidad, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteUnidadHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteUnidad request, CancellationToken cancellationToken)
        {
            var unidad = (Unidad)_httpContextAccessor.HttpContext.Items["Unidad"];

            unidad.EliminadoEn = DateTime.Now;
            unidad.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            unidad.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
