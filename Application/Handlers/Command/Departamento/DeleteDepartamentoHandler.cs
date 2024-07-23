using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class DeleteDepartamentoHandler : IRequestHandler<DeleteDepartamento, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteDepartamentoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public async Task<IActionResult> Handle(DeleteDepartamento request, CancellationToken cancellationToken)
        {
            var departamento = (EduServer_Plataform.Domain.Models.Departamento)_httpContextAccessor.HttpContext.Items["Departamento"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            departamento.EliminadoEn = DateTime.Now;
            departamento.EliminadoPor = userNameSesion;
            departamento.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
