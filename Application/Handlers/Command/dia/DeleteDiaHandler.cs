using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.dia
{
    public class DeleteDiaHandler : IRequestHandler<DeleteDia, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteDiaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteDia request, CancellationToken cancellationToken)
        {
            var dia = (Dia)_httpContextAccessor.HttpContext.Items["Dia"];

            dia.EliminadoEn = DateTime.Now;
            dia.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            dia.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
