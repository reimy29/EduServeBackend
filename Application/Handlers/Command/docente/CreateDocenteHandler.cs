using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docente
{
    public class CreateDocenteHandler : IRequestHandler<CreateDocente, DocenteDTO>
    {
        private readonly IDocente _docenterepository;
        private readonly eduserverContext _context;
        private readonly UserManager<UserValidate> _userManager;
        private readonly ILogger<CreateDocenteHandler> _logger;

        public CreateDocenteHandler(
            IDocente docenterepository,
            eduserverContext context,
            UserManager<UserValidate> userManager,
            ILogger<CreateDocenteHandler> logger)
        {
            _docenterepository = docenterepository;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public class ValidaDocente : AbstractValidator<CreateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El Id Persona no puede estar vacío");
            }
        }

        public async Task<DocenteDTO> Handle(CreateDocente request, CancellationToken cancellationToken)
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
                var existeDocente = await _context.Docente
                    .Where(d => d.IdPersona == request.IdPersona)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existeDocente != null)
                {
                    if (existeDocente.Habilitado == false)
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest, new
                        {
                            message = "El docente existe pero está deshabilitado."
                        });
                    }

                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        message = "La persona ya está registrada como Docente."
                    });
                }

                // 3️⃣ Validación global por Nombre + Apellido (como en tu código original)
                var existeNombreApellido = await (from p in _context.Persona
                                                  join d in _context.Docente on p.IdPersona equals d.IdPersona
                                                  where p.Nombre.Trim().ToLower() == nombreTrim &&
                                                        p.Apellido.Trim().ToLower() == apellidoTrim
                                                  select d).AnyAsync(cancellationToken);

                if (existeNombreApellido)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "Ya existe un Docente registrado con el mismo nombre y apellido." });
                }

                // 4️⃣ Validación global por Celular (como en tu código original)
                if (!string.IsNullOrWhiteSpace(celularTrim))
                {
                    var existeCelular = await (from p in _context.Persona
                                               join d in _context.Docente on p.IdPersona equals d.IdPersona
                                               where p.Celular == celularTrim
                                               select d).AnyAsync(cancellationToken);

                    if (existeCelular)
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest,
                            new { message = "Ya existe un Docente registrado con el mismo número de celular." });
                    }
                }

                // 5️⃣ Crear DTO
                var docente = new DocenteDTO
                {
                    IdPersona = request.IdPersona,
                    Cv = request.Cv,
                };

                // 6️⃣ Guardar en DB (Dapper)
                var nuevoDocente = await _docenterepository.RegisterDocente(docente, cancellationToken);

                if (nuevoDocente == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        message = "No se pudieron guardar los datos del docente."
                    });
                }

                // 7️⃣ Asignar rol con validación
                var usuario = await _userManager.FindByIdAsync(persona.Usuarioid);
                if (usuario == null)
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Usuario no encontrado" });

                // Validar rol duplicado
                if (await _userManager.IsInRoleAsync(usuario, "DOC"))
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        message = "El usuario ya tiene el rol DOC (Docente)."
                    });
                }

                // Asignar rol
                var resultado = await _userManager.AddToRoleAsync(usuario, "DOC");
                if (!resultado.Succeeded)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new
                    {
                        message = "No se pudo asignar el rol de docente."
                    });
                }

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Docente creado exitosamente. ID: {DocenteId}", nuevoDocente.IdDocente);

                return nuevoDocente;
            }
            catch (HandlerException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error inesperado al crear docente");
                throw new HandlerException(HttpStatusCode.InternalServerError,
                    new { message = "Error interno del servidor al crear docente." });
            }
        }
    }
}