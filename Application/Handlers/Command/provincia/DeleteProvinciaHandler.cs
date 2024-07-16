using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class DeleteProvinciaHandler : IRequestHandler<DeleteProvincia, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteProvinciaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Handle(DeleteProvincia request, CancellationToken cancellationToken)
        {
            var provincia = (Provincia)_httpContextAccessor.HttpContext.Items["Provincia"];

            provincia.EliminadoEn = DateTime.Now;
            provincia.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            provincia.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
