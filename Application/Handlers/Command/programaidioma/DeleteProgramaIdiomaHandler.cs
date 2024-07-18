using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class DeleteProgramaIdiomaHandler : IRequestHandler<DeleteProgramaIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteProgramaIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteProgramaIdioma request, CancellationToken cancellationToken)
        {
            var programaidioma = (ProgramaIdioma)_httpContextAccessor.HttpContext.Items["ProgramaIdioma"];

            programaidioma.EliminadoEn = DateTime.Now;
            programaidioma.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            programaidioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
