using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class CreateEstudianteHandler : IRequestHandler<CreateEstudiante, EstudianteDTO>
    {
        private readonly IEstudiante _estudianterepository;
        private readonly eduserverContext _context;
        private readonly UserManager<UserValidate> _userManager;
        public CreateEstudianteHandler(IEstudiante estudianterepository, eduserverContext context, UserManager<UserValidate> userManager)
        {
            _estudianterepository = estudianterepository;
            _context = context;
            _userManager = userManager;
        }

        public class ValidaEstudiante : AbstractValidator<CreateEstudiante>
        {
            public ValidaEstudiante()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El Id Persona no puede estar con un campo vacio");               
                RuleFor(x => x.IdTipoAdmision).NotEmpty().WithMessage("El Id Tipo de Admision no puede estar vacio");
            }
        }

        public async Task<EstudianteDTO> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var estudiante = new EstudianteDTO
                {
                    IdPersona = request.IdPersona,
                    OrganizacionSocial = request.OrganizacionSocial,
                    //IdOrganizacionSocial = request.IdOrganizacionSocial,
                    IdTipoAdmision = request.IdTipoAdmision
                };

                var nuevoEstudiante = await _estudianterepository.RegisterEstudiante(estudiante, cancellationToken);

                if (nuevoEstudiante == null) 
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del estudiante, verifique que los datos enviados sean validos" });
                }
                var persona = await _context.Persona.FindAsync(new object[] { request.IdPersona }, cancellationToken);

                if (persona == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Persona no encontrada" });
                }

                var usuarioId = persona.Usuarioid;
                var usuario = await _userManager.FindByIdAsync(usuarioId);
                if (usuario == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Usuario no encontrado" });
                }

                var resultado = await _userManager.AddToRoleAsync(usuario, "EST");
                if (!resultado.Succeeded)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo agregar el rol de estudiante al usuario" });
                }
                await transaction.CommitAsync(cancellationToken);
                return nuevoEstudiante;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
        
    }
}
