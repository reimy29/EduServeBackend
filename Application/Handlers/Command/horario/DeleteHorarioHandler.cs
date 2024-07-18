using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class DeleteHorarioHandler : IRequestHandler<DeleteHorario, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteHorarioHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteHorario request, CancellationToken cancellationToken)
        {
            var horario = (Horario)_httpContextAccessor.HttpContext.Items["Horario"];

            horario.EliminadoEn = DateTime.Now;
            horario.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            horario.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
