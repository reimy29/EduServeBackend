/*using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class ActualizarFechasModuloHandler : IRequestHandler<ActualizarFechasModuloQuery, string>
    {
        private readonly eduserverContext _context;

        public ActualizarFechasModuloHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<string> Handle(ActualizarFechasModuloQuery request, CancellationToken cancellationToken)
        {
            var modulos = await _context.Modulo
                .Include(m => m.Grupo)
                    .ThenInclude(g => g.Registro)
                .ToListAsync(cancellationToken);

            foreach (var modulo in modulos)
            {
                var registros = modulo.Grupo
                    .SelectMany(g => g.Registro)
                    .Where(r => r.FechaRegistro != null)
                    .ToList();

                if (registros.Any())
                {
                    var fechaInicio = registros.Min(r => r.FechaRegistro);
                    modulo.FechaInicio = fechaInicio;
                    modulo.FechaFin = new DateTime(
                        fechaInicio.Year,
                        fechaInicio.Month,
                        DateTime.DaysInMonth(fechaInicio.Year, fechaInicio.Month)
                    );
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return "Fechas actualizadas correctamente para todos los módulos.";
        }
    }
}*/
