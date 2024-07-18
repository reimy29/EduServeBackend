using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class DeleteModalidadHandler : IRequestHandler<DeleteModalidad, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteModalidadHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteModalidad request, CancellationToken cancellationToken)
        {
            var modalidad = (Modalidad)_httpContextAccessor.HttpContext.Items["Modalidad"];

            modalidad.EliminadoEn = DateTime.Now;
            modalidad.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            modalidad.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
