using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class CreateGrupoHandler : IRequestHandler<CreateGrupo, GrupoDTO>
    {
        private readonly IGrupo _gruporepository;
        private readonly eduserverContext _context;

        public CreateGrupoHandler(IGrupo gruporepository, eduserverContext context)
        {
            _gruporepository = gruporepository;
            _context = context;
        }
        public class ValidaGrupo : AbstractValidator<CreateGrupo>
        {
            public ValidaGrupo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                RuleFor(x => x.Cupos).NotEmpty().WithMessage("Ingrese los cupos, no se puede enviar un campo vacio");               
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el docente, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModalidad).NotEmpty().WithMessage("Ingrese la modalidad, no se puede enviar un campo vacio");
            }
        }
        public async Task<GrupoDTO> Handle(CreateGrupo request, CancellationToken cancellationToken)
        {
            // 1. Buscar el módulo destino basado en el IdModulo recibido
            var moduloDestino = await _context.Modulo
                .Include(m => m.IdIdiomaNavigation)
                .FirstOrDefaultAsync(m => m.IdModulo == request.IdModulo, cancellationToken);

            if (moduloDestino == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El módulo destino no existe." });
            }

            // 2. Obtener el módulo anterior dentro del mismo idioma (si existe)
            var modulosIdioma = await _context.Modulo
                .Where(m => m.IdIdioma == moduloDestino.IdIdioma)
                .OrderBy(m => m.Sigla)
                .ToListAsync(cancellationToken);

            var indiceModuloDestino = modulosIdioma.FindIndex(m => m.IdModulo == moduloDestino.IdModulo);

            // Variable para almacenar estudiantes aprobados
            List<Registro> estudiantesAprobados = new();

            if (indiceModuloDestino > 0) // Si existe un módulo anterior
            {
                var moduloAnterior = modulosIdioma[indiceModuloDestino - 1];

                // 3. Obtener el grupo del módulo anterior con el mismo turno, docente y modalidad
                var grupoAnterior = await _context.Grupo
                    .FirstOrDefaultAsync(g =>
                        g.IdModulo == moduloAnterior.IdModulo &&
                        g.IdTurno == request.IdTurno &&
                        g.IdDocente == request.IdDocente &&
                        g.IdModalidad == request.IdModalidad,
                        cancellationToken);

                if (grupoAnterior != null)
                {
                    // 4. Obtener estudiantes aprobados del módulo anterior
                    estudiantesAprobados = await _context.Registro
                        .Where(r => r.IdGrupo == grupoAnterior.IdGrupo && r.Estado == RegistroEstado.Aprobado)
                        .ToListAsync(cancellationToken);
                }
            }
            // 5. Definir los cupos dinámicamente asegurando espacio suficiente
            var cuposDefinidos = request.Cupos > 0 ? request.Cupos : 50;

            // 6. Verificar si los aprobados caben en los cupos disponibles
            if (estudiantesAprobados.Count > cuposDefinidos)
            {
                int cuposFaltantes = estudiantesAprobados.Count - cuposDefinidos;
                throw new HandlerException(HttpStatusCode.BadRequest,
                    new { message = $"No hay suficientes cupos. Faltan {cuposFaltantes} cupos para que pasen todos los aprobados." });
            }

            // 7. Ajustar los cupos disponibles
            var cuposFinales = cuposDefinidos - estudiantesAprobados.Count; // Restar aprobados a los cupos definidos
            // 8. Crear el nuevo grupo en el módulo destino
            var nuevoGrupo = new GrupoDTO
            {
                Nombre = request.Nombre,
                CuentaZoom = request.CuentaZoom?.Trim(),
                ContrasenaZoom = request.ContrasenaZoom?.Trim(),
                NombreAuxiliar = request.NombreAuxiliar?.Trim(),
                CelularAuxiliar = request.CelularAuxiliar?.Trim(),
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                IdTurno = request.IdTurno,
                IdModulo = moduloDestino.IdModulo,
                IdDocente = request.IdDocente,
                IdModalidad = request.IdModalidad,
                Cupos = cuposFinales // Cupos ajustados dinámicamente
            };

            try
            {
                var grupoCreado = await _gruporepository.RegisterGrupo(nuevoGrupo, cancellationToken);

                if (grupoCreado == null)
                {
                    throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error al crear el grupo en el nuevo módulo." });
                }

                // 7. Si hay estudiantes aprobados, registrarlos en el nuevo grupo
                if (estudiantesAprobados.Count > 0)
                {
                    var nuevosRegistros = estudiantesAprobados.Select(estudiante => new Registro
                    {
                        FechaRegistro = DateTime.Now,
                        Estado = RegistroEstado.Progreso,
                        IdGrupo = grupoCreado.IdGrupo,
                        IdEstudiante = estudiante.IdEstudiante,
                        Habilitado = true
                    }).ToList();

                    await _context.Registro.AddRangeAsync(nuevosRegistros, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                return grupoCreado;
            }
            catch (Exception ex)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error: " + ex.Message });
            }
        }
    }
}
