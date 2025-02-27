using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class UnirGrupoHandler : IRequestHandler<UnirGrupo, bool>
    {
        private readonly eduserverContext _context;

        public UnirGrupoHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UnirGrupo request, CancellationToken cancellationToken)
        {
            // Obtener los grupos por ID
            var grupo1 = await _context.Grupo
                .Include(g => g.IdModuloNavigation)
                    .ThenInclude(m => m.IdIdiomaNavigation)
                .Include(g => g.Registro)
                .FirstOrDefaultAsync(g => g.IdGrupo == request.Grupo1Id, cancellationToken);

            var grupo2 = await _context.Grupo
                .Include(g => g.IdModuloNavigation)
                    .ThenInclude(m => m.IdIdiomaNavigation)
                .Include(g => g.Registro)
                .FirstOrDefaultAsync(g => g.IdGrupo == request.Grupo2Id, cancellationToken);

            if (grupo1 == null || grupo2 == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Uno de los grupos no existe." });
            }

            // 🔹 Validación: Solo pueden unirse si pertenecen al mismo módulo e idioma
            if (grupo1.IdModulo != grupo2.IdModulo || grupo1.IdModuloNavigation.IdIdioma != grupo2.IdModuloNavigation.IdIdioma)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Los grupos deben pertenecer al mismo módulo e idioma para poder unirse." });
            }

            // Determinar cuál es el grupo con menos y más inscritos
            var grupoMenor = grupo1.Registro.Count <= grupo2.Registro.Count ? grupo1 : grupo2;
            var grupoMayor = grupo1.Registro.Count > grupo2.Registro.Count ? grupo1 : grupo2;

            // Verificar si la suma de estudiantes supera el cupo máximo
            int totalEstudiantes = grupoMenor.Registro.Count + grupoMayor.Registro.Count;
            int capacidadMaximaMayor = grupoMayor.Registro.Count + grupoMayor.Cupos;
         

            if (totalEstudiantes > capacidadMaximaMayor)
            {
                int estudiantesQueNoPuedenUnirse = totalEstudiantes - capacidadMaximaMayor;
                string mensajeError = $"No se pueden unir los grupos, superan el cupo máximo permitido. " +
                                      $"Para permitir la unión, debe actualizar los cupos disponibles del grupo {grupoMayor.Nombre} con un valor igual o mayor a " +
                                      $"{grupoMayor.Cupos + estudiantesQueNoPuedenUnirse} cupo(s). ";

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = mensajeError });
            }

            // Mover estudiantes del grupo con menos inscritos al otro
            var registrosAMover = grupoMenor.Registro.ToList();
            foreach (var registro in registrosAMover)
            {
                registro.IdGrupo = grupoMayor.IdGrupo;
            }

            // Actualizar el cupo del grupo mayor
            grupoMayor.Cupos -= registrosAMover.Count;

            // Restaurar los cupos del grupo menor a 50 antes de deshabilitarlo
            grupoMenor.Cupos = 50;

            // Calcular la nueva capacidad total del grupo mayor después de la unión
            int capacidadMaximaMayorActualizado = grupoMayor.Registro.Count + grupoMayor.Cupos;

            // Deshabilitar el grupo que se vacía
            grupoMenor.Habilitado = false;

            // Guardar cambios en la base de datos
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
