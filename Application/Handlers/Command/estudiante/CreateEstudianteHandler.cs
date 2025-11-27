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
        private readonly ILogger<CreateEstudianteHandler> _logger;

        public CreateEstudianteHandler(
            IEstudiante estudianterepository,
            eduserverContext context,
            UserManager<UserValidate> userManager,
            ILogger<CreateEstudianteHandler> logger)
        {
            _estudianterepository = estudianterepository;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public class ValidaEstudiante : AbstractValidator<CreateEstudiante>
        {
            public ValidaEstudiante()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El Id Persona no puede estar vacío");
                RuleFor(x => x.IdTipoAdmision).NotEmpty().WithMessage("El Id Tipo de Admision no puede estar vacío");
            }
        }

        public async Task<EstudianteDTO> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // 1️⃣ Obtener la persona enviada desde el frontend
                var persona = await _context.Persona
                    .FirstOrDefaultAsync(p => p.IdPersona == request.IdPersona, cancellationToken);

                if (persona == null)
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Persona no encontrada" });

                // Normalizar datos para validaciones (como en tu código original)
                var nombreTrim = persona.Nombre?.Trim().ToLower();
                var apellidoTrim = persona.Apellido?.Trim().ToLower();
                var celularTrim = persona.Celular?.Trim();

                // 2️⃣ Validación por ID Persona
                if (await _context.Estudiante.AnyAsync(e => e.IdPersona == request.IdPersona, cancellationToken))
                {
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "La persona ya tiene un registro como Estudiante." });
                }

                // 3️⃣ Validación global por Nombre + Apellido (como en tu código original)
                var existeNombreApellido = await (from p in _context.Persona
                                                  join e in _context.Estudiante on p.IdPersona equals e.IdPersona
                                                  where p.Nombre.Trim().ToLower() == nombreTrim &&
                                                        p.Apellido.Trim().ToLower() == apellidoTrim
                                                  select e).AnyAsync(cancellationToken);

                if (existeNombreApellido)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "Ya existe un Estudiante registrado con el mismo nombre y apellido." });
                }

                // 4️⃣ Validación global por Celular (como en tu código original)
                if (!string.IsNullOrWhiteSpace(celularTrim))
                {
                    var existeCelular = await (from p in _context.Persona
                                               join e in _context.Estudiante on p.IdPersona equals e.IdPersona
                                               where p.Celular == celularTrim
                                               select e).AnyAsync(cancellationToken);

                    if (existeCelular)
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest,
                            new { message = "Ya existe un Estudiante registrado con el mismo número de celular." });
                    }
                }

                // 5️⃣ Validar tipo de admisión
                var tipoAdmision = await _context.TipoAdmision
                    .FirstOrDefaultAsync(t => t.IdTipoAdmision == request.IdTipoAdmision, cancellationToken);

                if (tipoAdmision == null)
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Tipo de admisión no válido." });

                int? credito = request.Credito;
                bool esBecario = tipoAdmision.Nombre.Equals("Becario", StringComparison.OrdinalIgnoreCase);
                bool esRegular = tipoAdmision.Nombre.Equals("Regular", StringComparison.OrdinalIgnoreCase);

                if (esRegular)
                    credito = 0;
                else if (esBecario && (credito == null || credito <= 0))
                {
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "Becarios deben tener un crédito asignado y mayor a 0." });
                }

                // 6️⃣ Crear DTO para el repositorio
                var estudianteDTO = new EstudianteDTO
                {
                    IdPersona = request.IdPersona,
                    OrganizacionSocial = request.OrganizacionSocial?.Trim(),
                    Credito = credito,
                    IdTipoAdmision = request.IdTipoAdmision
                };

                // 7️⃣ Registrar estudiante (Dapper)
                var nuevoEstudiante = await _estudianterepository.RegisterEstudiante(estudianteDTO, cancellationToken);

                if (nuevoEstudiante == null)
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "No se guardaron los datos del estudiante." });

                // 8️⃣ Asignar rol con validación
                var usuario = await _userManager.FindByIdAsync(persona.Usuarioid);
                if (usuario == null)
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Usuario no encontrado" });

                if (await _userManager.IsInRoleAsync(usuario, "EST"))
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "El usuario ya tiene el rol EST." });

                var resultRol = await _userManager.AddToRoleAsync(usuario, "EST");
                if (!resultRol.Succeeded)
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "No se pudo asignar el rol de estudiante." });

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Estudiante creado exitosamente. ID: {EstudianteId}", nuevoEstudiante.IdEstudiante);

                return nuevoEstudiante;
            }
            catch (HandlerException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error inesperado al crear estudiante");
                throw new HandlerException(HttpStatusCode.InternalServerError,
                    new { message = "Error interno del servidor al crear estudiante." });
            }
        }
    }
}