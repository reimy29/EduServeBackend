using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docente
{
    public class DeleteDocenteHandler : IRequestHandler<DeleteDocente, IActionResult>
    {     
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;
        public DeleteDocenteHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaDocente : AbstractValidator<DeleteDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
            }
        }

        public async Task<IActionResult> Handle(DeleteDocente request, CancellationToken cancellationToken)
        {
            var docente =  (Docente)_httpContextAccessor.HttpContext.Items["Docente"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            docente.EliminadoEn = DateTime.Now;
            docente.EliminadoPor = userNameSesion;
            docente.Habilitado = false;
            var eliminarDocente = await _context.SaveChangesAsync(cancellationToken);        
            if (eliminarDocente > 0)
            {
                return new NoContentResult();
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Ha ocurrido un error al eliminar los datos del docente, intente nuevamente" });
        }
    }

}
