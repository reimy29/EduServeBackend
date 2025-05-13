using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Persistence;
//using AutoMapper;
using MediatR;
//using System.Net;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class UpdateRegistroHandler : IRequestHandler<UpdateRegistro, RegistroDTO>
    {
        private readonly eduserverContext _context;
        private readonly IRegistro _registrorepository;
        //private readonly IMapper _mapper;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateRegistroHandler(eduserverContext context, IRegistro registrorepository, IUserSesion userSesion)
        {
            _context = context;
            _registrorepository = registrorepository;
            //_mapper = mapper;
            //_httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<RegistroDTO> Handle(UpdateRegistro request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"🔍 Iniciando actualización del registro {request.IdRegistro}");

            // 1. Obtener el registro actual ANTES de la actualización
            var registroExistente = await _registrorepository.ObtenerRegistroId(request.IdRegistro);
            if (registroExistente == null)
            {
                Console.WriteLine("❌ El registro no existe.");
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "El registro no existe." });
            }

            // 2. Obtener el PlazoNotas del grupo asociado
            var plazoNotas = await _context.PlazoNotas
                .Where(p => p.IdGrupo == registroExistente.IdGrupo)
                .FirstOrDefaultAsync(cancellationToken);

            if (plazoNotas == null)
            {
                Console.WriteLine("❌ No se encontró un plazo de notas para este grupo.");
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "No se encontró un plazo de notas para este grupo." });
            }

            // 3. Validar si el plazo está vigente
            DateTime fechaActual = DateTime.UtcNow;

            // Validar si el plazo regular está vigente
            bool plazoVigente = fechaActual >= plazoNotas.FechaInicio.ToUniversalTime() &&
                                fechaActual <= plazoNotas.FechaFin.ToUniversalTime();

            if (!plazoVigente)
            {
                Console.WriteLine("⏳ Verificando si hay una extensión de plazo válida...");

                // Obtener el docente del grupo
                var grupo = await _context.Grupo
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.IdGrupo == registroExistente.IdGrupo, cancellationToken);

                if (grupo == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "El grupo no existe." });
                }

                // Convertir fechas a UTC antes de la consulta
                var fechaInicioUtc = fechaActual;
                var fechaFinUtc = fechaActual;

                var hayExtensionValida = await _context.PlazoNotas.AnyAsync(e =>
                    e.IdGrupo == grupo.IdGrupo &&
                    fechaInicioUtc >= e.FechaInicio &&
                    fechaFinUtc <= e.FechaFin &&
                    (e.IdDocente == null || e.IdDocente == grupo.IdDocente),
                    cancellationToken);

                if (!hayExtensionValida)
                {
                    Console.WriteLine("⛔ No se pueden actualizar notas fuera del plazo ni con una extensión válida.");
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pueden actualizar notas fuera del plazo ni con una extensión válida." });
                }

                Console.WriteLine("✅ Se encontró una extensión válida. Se permite la actualización.");
            }

            /*DateTime fechaActual = DateTime.UtcNow;
            if (fechaActual < plazoNotas.FechaInicio.ToUniversalTime() ||
                fechaActual > plazoNotas.FechaFin.ToUniversalTime())
            {
                Console.WriteLine("⛔ No se pueden actualizar notas fuera del plazo permitido.");
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pueden actualizar notas fuera del plazo permitido." });
            }*/

            var registroData = new RegistroDTO
            {
                IdRegistro = request.IdRegistro,
                FechaRegistro = request.FechaRegistro ?? registroExistente.FechaRegistro,
                //Estado = request.Estado ?? registroExistente.Estado, // Sobrescrito por el SP
                //EstaCongelado = request.EstaCongelado, // Estado de congelación
                //TipoCongelacion = request.TipoCongelacion, // Tipo de congelación (Voluntario/Institucional)
                NotaFinal = request.NotaFinal ?? registroExistente.NotaFinal,
                TotalPrecio = request.TotalPrecio ?? registroExistente.TotalPrecio,
                IdGrupo = request.IdGrupo ?? registroExistente.IdGrupo,
                IdEstudiante = request.IdEstudiante ?? registroExistente.IdEstudiante,
                ParticipacionBloque1 = request.ParticipacionBloque1 ?? registroExistente.ParticipacionBloque1,
                WritingBloque1 = request.WritingBloque1 ?? registroExistente.WritingBloque1,
                SpeakingBloque1 = request.SpeakingBloque1 ?? registroExistente.SpeakingBloque1,
                TareasBloque1 = request.TareasBloque1 ?? registroExistente.TareasBloque1,
                ExamenBloque1 = request.ExamenBloque1 ?? registroExistente.ExamenBloque1,
                PromedioBloque1 = request.PromedioBloque1 ?? registroExistente.PromedioBloque1,
                ParticipacionBloque2 = request.ParticipacionBloque2 ?? registroExistente.ParticipacionBloque2,
                WritingBloque2 = request.WritingBloque2 ?? registroExistente.WritingBloque2,
                SpeakingBloque2 = request.SpeakingBloque2 ?? registroExistente.SpeakingBloque2,
                TareasBloque2 = request.TareasBloque2 ?? registroExistente.TareasBloque2,
                ExamenBloque2 = request.ExamenBloque2 ?? registroExistente.ExamenBloque2,
                PromedioBloque2 = request.PromedioBloque2 ?? registroExistente.PromedioBloque2,
                PuntosExtras = request.PuntosExtras ?? registroExistente.PuntosExtras,
                ActualizadoEn = DateTime.UtcNow,
                ActualizadoPor = "UsuarioActual"
            };

            // 5. Actualizar el registro PRIMERO (ejecuta el stored procedure)
            Console.WriteLine("📌 Enviando datos para actualizar el registro...");
            var registroActualizado = await _registrorepository.UpdateRegistro(registroData, cancellationToken);

            if (registroActualizado == null)
            {
                Console.WriteLine("❌ No se pudo actualizar el registro.");
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo actualizar el registro." });
            }

            // 6. Logs críticos para verificar estados
            Console.WriteLine($"🔍 Estado anterior: {registroExistente.Estado}");
            Console.WriteLine($"🔍 Estado nuevo: {registroActualizado.Estado}");
            Console.WriteLine($"🔍 NotaFinal calculada: {registroActualizado.NotaFinal}");

            // 7. Obtener el estudiante DESPUÉS de actualizar el registro
            var estudiante = await _context.Estudiante
                .Include(e => e.IdTipoAdmisionNavigation)
                .FirstOrDefaultAsync(e => e.IdEstudiante == registroActualizado.IdEstudiante, cancellationToken);

            if (estudiante == null)
            {
                Console.WriteLine("❌ El estudiante no existe.");
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "El estudiante no existe." });
            }

            Console.WriteLine($"👨‍🎓 Estudiante actualizado: {estudiante.IdEstudiante}");
            Console.WriteLine($"🎓 Tipo de admisión: {estudiante.IdTipoAdmisionNavigation.Nombre}");
            Console.WriteLine($"💰 Crédito actual: {estudiante.Credito}");

            // 8. Determinar si el estado cambió a "Aprobado"
            bool esBecario = estudiante.IdTipoAdmisionNavigation.Nombre.Equals("Becario", StringComparison.OrdinalIgnoreCase);
            bool estadoAnteriorAprobado = registroExistente.Estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase);
            bool estadoNuevoAprobado = registroActualizado.Estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase);
            bool estadoCambiaAAprobado = !estadoAnteriorAprobado && estadoNuevoAprobado;

            Console.WriteLine($"📌 ¿Estado cambia a Aprobado? {estadoCambiaAAprobado}");
            Console.WriteLine($"📌 ¿Es Becario? {esBecario}");

            // 9. Restar crédito solo si es becario y el estado cambió a Aprobado
            if (esBecario && estadoCambiaAAprobado)
            {
                Console.WriteLine($"🛠️ Intentando restar crédito...");
                if (estudiante.Credito > 0)
                {
                    estudiante.Credito -= 1;
                    Console.WriteLine($"✅ Crédito actualizado: {estudiante.Credito}");
                    _context.Estudiante.Update(estudiante);
                    await _context.SaveChangesAsync(cancellationToken); // Guardar solo el crédito
                }
                else
                {
                    Console.WriteLine("⚠️ No hay créditos suficientes.");
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No hay créditos suficientes." });
                }
            }

            // 10. Guardar cambios finales
            await _context.SaveChangesAsync(cancellationToken);
            Console.WriteLine("✅ Todos los cambios guardados correctamente.");

            return registroActualizado;
        }
    }
}
