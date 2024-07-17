using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class DeleteProgramaHandler : IRequestHandler<DeletePrograma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteProgramaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeletePrograma request, CancellationToken cancellationToken)
        {
            var programa = (Programa)_httpContextAccessor.HttpContext.Items["Programa"];

            programa.EliminadoEn = DateTime.Now;
            programa.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            programa.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
