using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class DeletePaisHandler : IRequestHandler<DeletePais, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

       public DeletePaisHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeletePais request, CancellationToken cancellationToken)
        {
            var pais = (Pais)_httpContextAccessor.HttpContext.Items["Pais"];

            pais.EliminadoEn = DateTime.Now;
            pais.EliminadoPor = "yo luis, te elimine";
            pais.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
                
        }
    }
}
