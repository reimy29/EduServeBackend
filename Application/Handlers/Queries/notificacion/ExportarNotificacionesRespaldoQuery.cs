using OfficeOpenXml;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Queries.notificacion
{
    public class ExportarNotificacionesRespaldoQuery : IRequest<byte[]>
    {
        public int? Mes { get; set; }
        public int? Año { get; set; }
    }

    public class ExportarNotificacionesRespaldoHandler : IRequestHandler<ExportarNotificacionesRespaldoQuery, byte[]>
    {
        private readonly eduserverContext _context;

        public ExportarNotificacionesRespaldoHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<byte[]> Handle(ExportarNotificacionesRespaldoQuery request, CancellationToken cancellationToken)
        {
            // Consulta base
            var query = _context.NotificacionesLeidasRespaldo
                .OrderByDescending(n => n.FechaLectura);

            // Aplicar filtros si se especifican
            if (request.Mes.HasValue && request.Año.HasValue)
            {
                query = query.Where(n => n.FechaLectura.Month == request.Mes.Value &&
                                       n.FechaLectura.Year == request.Año.Value)
                           .OrderByDescending(n => n.FechaLectura);
            }

            var datos = await query.ToListAsync(cancellationToken);

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Notificaciones Leídas");

                // Encabezados
                worksheet.Cells[1, 1].Value = "Nombre Estudiante";
                worksheet.Cells[1, 2].Value = "Fecha Envío";
                worksheet.Cells[1, 3].Value = "Fecha Lectura";
                worksheet.Cells[1, 4].Value = "Mensaje";

                // Datos
                for (int i = 0; i < datos.Count; i++)
                {
                    var fila = i + 2;
                    worksheet.Cells[fila, 1].Value = datos[i].NombreEstudiante;
                    worksheet.Cells[fila, 2].Value = datos[i].FechaEnvio.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[fila, 3].Value = datos[i].FechaLectura.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[fila, 4].Value = datos[i].MensajeAdministrativoBase;
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
        }
    }
}