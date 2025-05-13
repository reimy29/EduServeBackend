using ClosedXML.Excel;
using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class GetAsistenciaGrupoExportQueryHandler : IRequestHandler<GetAsistenciaGrupoExportQuery, byte[]>
    {
        private readonly eduserverContext _context;

        public GetAsistenciaGrupoExportQueryHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<byte[]> Handle(GetAsistenciaGrupoExportQuery request, CancellationToken cancellationToken)
        {
            var grupo = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation)
                        .ThenInclude(h => h.IdDiaNavigation)
                .Include(g => g.Registro)
                    .ThenInclude(r => r.IdEstudianteNavigation)
                        .ThenInclude(e => e.IdPersonaNavigation)
                .Include(g => g.Registro)
                    .ThenInclude(r => r.Asistencia)
                        .ThenInclude(a => a.IdTipoAsistenciaNavigation)
                .FirstOrDefaultAsync(g => g.IdGrupo == request.IdGrupo, cancellationToken);

            if (grupo == null)
                throw new Exception("Grupo no encontrado");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Asistencia");

            // ==== Estilos ====
            var titleStyle = workbook.Style;
            titleStyle.Font.Bold = true;
            titleStyle.Font.FontSize = 14;
            titleStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var subtitleStyle = workbook.Style;
            subtitleStyle.Font.Bold = true;
            subtitleStyle.Font.FontSize = 12;
            subtitleStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var headerStyle = workbook.Style;
            headerStyle.Font.Bold = true;
            headerStyle.Fill.BackgroundColor = XLColor.LightGray;
            headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerStyle.Border.InsideBorder = XLBorderStyleValues.Thin;

            var dataStyle = workbook.Style;
            dataStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataStyle.Border.InsideBorder = XLBorderStyleValues.Thin;
            dataStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var nameStyle = workbook.Style;
            nameStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            nameStyle.Border.InsideBorder = XLBorderStyleValues.Thin;
            nameStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            var infoStyle = workbook.Style;
            infoStyle.Font.Bold = true;

            // ==== Encabezado principal ====
            worksheet.Cell("A1").Value = "LISTA DE ASISTENCIA";
            worksheet.Range("A1:Z1").Merge();
            worksheet.Cell("A1").Style = titleStyle;

            // ==== Información del grupo ====
            var docente = grupo.IdDocenteNavigation?.IdPersonaNavigation;
            worksheet.Cell("A2").Value = "Docente:";
            worksheet.Cell("B2").Value = docente != null
                ? $"{docente.Nombre} {docente.Apellido}"
                : "Sin asignar";
            worksheet.Cell("B2").Style = infoStyle;

            worksheet.Cell("D2").Value = "Grupo:";
            worksheet.Cell("E2").Value = grupo.Nombre;
            worksheet.Range("E2:G2").Merge();
            worksheet.Cell("E2").Style = infoStyle;

            worksheet.Cell("A3").Value = "Celular docente:";
            worksheet.Cell("B3").Value = docente?.Celular ?? "No disponible";
            worksheet.Cell("B3").Style = infoStyle;

            // ==== Horario del grupo ====
            if (grupo.HorarioGrupo != null && grupo.HorarioGrupo.Any())
            {
                worksheet.Cell("D3").Value = "Horario:";
                worksheet.Cell("E3").Value = string.Join(", ", grupo.HorarioGrupo.Select(hg =>
                    $"{hg.IdHorarioNavigation?.IdDiaNavigation?.Nombre} " +
                    $"{hg.IdHorarioNavigation?.HoraInicio:hh\\:mm}-" +
                    $"{hg.IdHorarioNavigation?.HoraFin:hh\\:mm}" +
                    $"{(hg.NroAula.HasValue ? $" (Aula {hg.NroAula})" : "")}"));
                worksheet.Range("E3:G3").Merge();
                worksheet.Cell("E3").Style = infoStyle;
            }

            // ==== Obtener todas las fechas de asistencia únicas ====
            var fechasAsistencia = grupo.Registro
                .SelectMany(r => r.Asistencia)
                .Select(a => a.FechaAsistencia.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            // ==== Encabezados de columnas ====
            worksheet.Cell("A5").Value = "N°";
            worksheet.Cell("B5").Value = "Estudiante";
            worksheet.Cell("C5").Value = "Celular";

            // Columnas de fechas
            int columnaFecha = 4; // Empieza en columna D
            foreach (var fecha in fechasAsistencia)
            {
                worksheet.Cell(5, columnaFecha).Value = fecha.ToString("dd/MM/yyyy");
                columnaFecha++;
            }

            // Aplicar estilo a los encabezados
            worksheet.Range(5, 1, 5, columnaFecha - 1).Style = headerStyle;

            // ==== Cuerpo de datos ====
            int fila = 6;
            int nro = 1;

            foreach (var registro in grupo.Registro.OrderBy(r => r.IdEstudianteNavigation.IdPersonaNavigation.Nombre))
            {
                var estudiante = registro.IdEstudianteNavigation.IdPersonaNavigation;

                // Datos básicos del estudiante
                worksheet.Cell(fila, 1).Value = nro++;
                worksheet.Cell(fila, 2).Value = $"{estudiante.Nombre} {estudiante.Apellido}";
                worksheet.Cell(fila, 3).Value = estudiante.Celular;

                // Asistencias por fecha
                columnaFecha = 4;
                foreach (var fecha in fechasAsistencia)
                {
                    var asistencia = registro.Asistencia
                        .FirstOrDefault(a => a.FechaAsistencia.Date == fecha);

                    worksheet.Cell(fila, columnaFecha).Value = asistencia != null ?
                        asistencia.IdTipoAsistenciaNavigation?.Sigla ?? "P" : "F";
                    columnaFecha++;
                }

                // Aplicar estilos
                worksheet.Cell(fila, 2).Style = nameStyle;
                worksheet.Range(fila, 1, fila, columnaFecha - 1).Style = dataStyle;

                fila++;
            }

            // ==== Leyenda de tipos de asistencia ====
            worksheet.Cell(fila + 1, 1).Value = "Tipo de Asistencia:";
            worksheet.Cell(fila + 1, 1).Style = infoStyle;

            // Obtener todos los tipos de asistencia usados
            var tiposAsistencia = grupo.Registro
                .SelectMany(r => r.Asistencia)
                .Select(a => a.IdTipoAsistenciaNavigation)
                .Distinct()
                .ToList();

            int leyendaCol = 2;
            foreach (var tipo in tiposAsistencia)
            {
                if (tipo != null)
                {
                    worksheet.Cell(fila + 1, leyendaCol).Value = $"{tipo.Sigla} = {tipo.Nombre}";
                    leyendaCol++;
                }
            }
            worksheet.Cell(fila + 1, leyendaCol).Value = "F = Falta";
            worksheet.Range(fila + 1, 1, fila + 1, leyendaCol).Style = infoStyle;

            // ==== Ajustes finales ====
            // Ajustar anchos de columnas
            worksheet.Column(1).Width = 4;   // N°
            worksheet.Column(2).Width = 30; // Nombres
            worksheet.Column(3).Width = 12; // Celular

            // Ajustar anchos de columnas de fechas
            for (int i = 4; i < columnaFecha; i++)
            {
                worksheet.Column(i).Width = 10;
            }

            // Bordes para toda la tabla
            var dataRange = worksheet.Range(5, 1, fila - 1, columnaFecha - 1);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Congelar encabezados
            worksheet.SheetView.FreezeRows(5);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}

