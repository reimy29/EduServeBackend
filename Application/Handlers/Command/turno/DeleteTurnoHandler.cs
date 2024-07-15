using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class DeleteTurnoHandler : IRequestHandler<DeleteTurno, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteTurnoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteTurno request, CancellationToken cancellationToken)
        {
            var turno = (Turno)_httpContextAccessor.HttpContext.Items["Turno"];

            turno.EliminadoEn = DateTime.Now;
            turno.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            turno.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
