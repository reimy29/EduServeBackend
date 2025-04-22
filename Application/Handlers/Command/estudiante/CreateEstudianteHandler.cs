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
using Microsoft.EntityFrameworkCore;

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
                // 1. Obtener el tipo de admisión desde la base de datos
                var tipoAdmision = await _context.TipoAdmision
                    .FirstOrDefaultAsync(t => t.IdTipoAdmision == request.IdTipoAdmision, cancellationToken);

                if (tipoAdmision == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Tipo de admisión no válido." });
                }

                // 2. Validar crédito según el tipo de admisión
                int? credito = request.Credito;
                bool esBecario = tipoAdmision.Nombre.Equals("Becario", StringComparison.OrdinalIgnoreCase);
                bool esRegular = tipoAdmision.Nombre.Equals("Regular", StringComparison.OrdinalIgnoreCase);

                if (esRegular)
                {
                    credito = 0;
                }
                else if (esBecario)
                {
                    if (credito == null || credito <= 0)
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest, new
                        {
                            message = "Becarios deben tener un crédito asignado y mayor a 0."
                        });
                    }
                }

                // 3. Construir el DTO del estudiante
                var estudiante = new EstudianteDTO
                {
                    IdPersona = request.IdPersona,
                    OrganizacionSocial = request.OrganizacionSocial?.Trim(),
                    Credito = credito,
                    IdTipoAdmision = request.IdTipoAdmision
                };

                // 4. Registrar el estudiante
                var nuevoEstudiante = await _estudianterepository.RegisterEstudiante(estudiante, cancellationToken);
                if (nuevoEstudiante == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        message = "No se guardaron los datos del estudiante. Verifique que los datos sean válidos."
                    });
                }

                // 5. Obtener la persona asociada
                var persona = await _context.Persona.FindAsync(new object[] { request.IdPersona }, cancellationToken);
                if (persona == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Persona no encontrada" });
                }

                // 6. Obtener el usuario y asignar el rol "EST"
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
