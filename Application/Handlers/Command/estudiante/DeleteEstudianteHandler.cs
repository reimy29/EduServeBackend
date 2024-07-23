using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class DeleteEstudianteHandler : IRequestHandler<DeleteEstudiante, IActionResult>
    {

        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public DeleteEstudianteHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaEstudiante : AbstractValidator<DeleteEstudiante>
        {
            public ValidaEstudiante()
            {
                RuleFor(x => x.IdEstudiante).NotEmpty().WithMessage("El campo IdEstudiante no puede estar vacio");
            }
        }


        public async Task<IActionResult> Handle(DeleteEstudiante request, CancellationToken cancellationToken)
        {
            var estudiante = (Estudiante)_httpContextAccessor.HttpContext.Items["Estudiante"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            estudiante.EliminadoEn = DateTime.Now;
            estudiante.EliminadoPor = userNameSesion; //despues se cambia por user en sesion
            estudiante.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);           
            return new NoContentResult();
        }
    }
}
