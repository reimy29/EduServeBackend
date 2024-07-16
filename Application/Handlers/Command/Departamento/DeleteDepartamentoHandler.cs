using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class DeleteDepartamentoHandler : IRequestHandler<DeleteDepartamento, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteDepartamentoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Handle(DeleteDepartamento request, CancellationToken cancellationToken)
        {
            var departamento = (EduServer_Plataform.Domain.Models.Departamento)_httpContextAccessor.HttpContext.Items["Departamento"];

            departamento.EliminadoEn = DateTime.Now;
            departamento.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            departamento.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
