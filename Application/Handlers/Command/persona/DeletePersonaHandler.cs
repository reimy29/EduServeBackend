using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class DeletePersonaHandler : IRequestHandler<DeletePersona, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeletePersonaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public async Task<IActionResult> Handle(DeletePersona request, CancellationToken cancellationToken)
        {
            var persona = (Persona)_httpContextAccessor.HttpContext.Items["Persona"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            persona.EliminadoEn = DateTime.Now;
            persona.EliminadoPor = userNameSesion; //despues se cambia por user en sesion
            persona.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la persona" });
        }
    }
}
