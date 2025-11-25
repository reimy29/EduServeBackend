using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class GetNotasGrupoExportQueryHandler : IRequestHandler<GetNotasGrupoExportQuery, byte[]>
    {
        private readonly eduserverContext _context;
        public GetNotasGrupoExportQueryHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<byte[]> Handle(GetNotasGrupoExportQuery request, CancellationToken cancellationToken)
        {
            var grupo = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.Registro)
                    .ThenInclude(r => r.IdEstudianteNavigation)
                        .ThenInclude(e => e.IdPersonaNavigation)
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation) // Incluir la relación con Horario
                        .ThenInclude(h => h.IdDiaNavigation)   // Incluir el día si es necesario
                .FirstOrDefaultAsync(g => g.IdGrupo == request.IdGrupo, cancellationToken);

            if (grupo == null)
                throw new Exception("Grupo no encontrado");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Notas");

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
            dataStyle.NumberFormat.Format = "0.0";

            var nameStyle = workbook.Style;
            nameStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            nameStyle.Border.InsideBorder = XLBorderStyleValues.Thin;
            nameStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            var infoStyle = workbook.Style;
            infoStyle.Font.Bold = true;

            // ==== Encabezado principal ====
            worksheet.Cell("A1").Value = "CONTROL DE NOTAS";
            worksheet.Range("A1:R1").Merge();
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

            worksheet.Cell("A3").Value = "Celular:";
            worksheet.Cell("B3").Value = docente?.Celular ?? "No disponible";
            worksheet.Cell("B3").Style = infoStyle;

            // ==== Horario del grupo ====
            if (grupo.HorarioGrupo != null && grupo.HorarioGrupo.Any())
            {
                worksheet.Cell("D3").Value = "Horario:";
                worksheet.Cell("E3").Value = string.Join(", ", grupo.HorarioGrupo.Select(hg =>
                    $"{hg.IdHorarioNavigation?.IdDiaNavigation?.Nombre} " +
                    $"{hg.IdHorarioNavigation?.HoraInicio.ToString(@"hh\:mm")}-" +
                    $"{hg.IdHorarioNavigation?.HoraFin.ToString(@"hh\:mm")}" +
                    $"{(hg.NroAula.HasValue ? $" (Aula {hg.NroAula})" : "")}"));
                worksheet.Range("E3:G3").Merge();
                worksheet.Cell("E3").Style = infoStyle;
            }

            // ==== Subtítulos de bloques ====
            // Bloque 1 (columnas D-I)
            worksheet.Cell("D5").Value = "BLOQUE 1 (50%)";
            worksheet.Range("D5:I5").Merge();
            worksheet.Cell("D5").Style = subtitleStyle;

            // Bloque 2 (columnas J-O)
            worksheet.Cell("J5").Value = "BLOQUE 2 (50%)";
            worksheet.Range("J5:O5").Merge();
            worksheet.Cell("J5").Style = subtitleStyle;

            // ==== Encabezados de columnas ====
            // Columnas fijas
            worksheet.Cell("A6").Value = "N°";
            worksheet.Cell("B6").Value = "NOMBRE DE ESTUDIANTES";
            worksheet.Cell("C6").Value = "CELULAR";

            // Encabezados Bloque 1
            worksheet.Cell("D6").Value = "PARTICIPACIÓN";
            worksheet.Cell("E6").Value = "WRITING";
            worksheet.Cell("F6").Value = "SPEAKING";
            worksheet.Cell("G6").Value = "TAREAS";
            worksheet.Cell("H6").Value = "EXAMEN";
            worksheet.Cell("I6").Value = "PROMEDIO";

            // Encabezados Bloque 2
            worksheet.Cell("J6").Value = "PARTICIPACIÓN";
            worksheet.Cell("K6").Value = "WRITING";
            worksheet.Cell("L6").Value = "SPEAKING";
            worksheet.Cell("M6").Value = "TAREAS";
            worksheet.Cell("N6").Value = "EXAMEN";
            worksheet.Cell("O6").Value = "PROMEDIO";

            // Columnas finales
            worksheet.Cell("P6").Value = "PUNTOS EXTRAS";
            worksheet.Cell("Q6").Value = "NOTA FINAL";
            worksheet.Cell("R6").Value = "ESTADO";

            // Aplicar estilo a todos los encabezados
            worksheet.Range("A6:R6").Style = headerStyle;

            // Ajustar anchos de columnas
            worksheet.Column(1).Width = 4;   // N°
            worksheet.Column(2).Width = 30; // Nombres
            worksheet.Column(3).Width = 12; // Celular
            worksheet.Column(4).Width = 12; // Participación 1
            worksheet.Column(5).Width = 10; // Writing 1
            worksheet.Column(6).Width = 10; // Speaking 1
            worksheet.Column(7).Width = 10; // Tareas 1
            worksheet.Column(8).Width = 10; // Examen 1
            worksheet.Column(9).Width = 10; // Promedio 1
            worksheet.Column(10).Width = 12; // Participación 2
            worksheet.Column(11).Width = 10; // Writing 2
            worksheet.Column(12).Width = 10; // Speaking 2
            worksheet.Column(13).Width = 10; // Tareas 2
            worksheet.Column(14).Width = 10; // Examen 2
            worksheet.Column(15).Width = 10; // Promedio 2
            worksheet.Column(16).Width = 12; // Puntos extras
            worksheet.Column(17).Width = 10; // Nota final
            worksheet.Column(18).Width = 10; // Estado

            // ==== Cuerpo de datos ====
            int row = 7; // Empezamos en la fila 7 porque agregamos el horario
            int nro = 1;

            //foreach (var registro in grupo.Registro.OrderBy(r => r.IdEstudianteNavigation.IdPersonaNavigation.Nombre))
            foreach (var registro in grupo.Registro
                .Where(r => r.Habilitado == true)
                .OrderBy(r => r.IdEstudianteNavigation.IdPersonaNavigation.Nombre))
            {
                var estudiante = registro.IdEstudianteNavigation.IdPersonaNavigation;

                // Datos básicos
                worksheet.Cell(row, 1).Value = nro++;
                worksheet.Cell(row, 1).Style.NumberFormat.Format = "0"; // Formato entero sin decimales
                worksheet.Cell(row, 2).Value = $"{estudiante.Nombre} {estudiante.Apellido}";
                worksheet.Cell(row, 3).Value = estudiante.Celular;

                // Bloque 1
                worksheet.Cell(row, 4).Value = registro.ParticipacionBloque1;
                worksheet.Cell(row, 5).Value = registro.WritingBloque1;
                worksheet.Cell(row, 6).Value = registro.SpeakingBloque1;
                worksheet.Cell(row, 7).Value = registro.TareasBloque1;
                worksheet.Cell(row, 8).Value = registro.ExamenBloque1;
                worksheet.Cell(row, 9).Value = registro.PromedioBloque1;

                // Bloque 2
                worksheet.Cell(row, 10).Value = registro.ParticipacionBloque2;
                worksheet.Cell(row, 11).Value = registro.WritingBloque2;
                worksheet.Cell(row, 12).Value = registro.SpeakingBloque2;
                worksheet.Cell(row, 13).Value = registro.TareasBloque2;
                worksheet.Cell(row, 14).Value = registro.ExamenBloque2;
                worksheet.Cell(row, 15).Value = registro.PromedioBloque2;

                // Totales
                worksheet.Cell(row, 16).Value = registro.PuntosExtras;
                worksheet.Cell(row, 17).Value = registro.NotaFinal;
                worksheet.Cell(row, 18).Value = registro.Estado.ToString();

                // Aplicar estilos
                worksheet.Cell(row, 2).Style = nameStyle; // Nombre alineado a la izquierda
                worksheet.Range(row, 2, row, 18).Style = dataStyle;
                worksheet.Cell(row, 2).Style = nameStyle; // Sobreescribir estilo de nombre

                row++;
            }

            // Bordes para toda la tabla
            var dataRange = worksheet.Range(6, 1, row - 1, 18);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Congelar encabezados
            worksheet.SheetView.FreezeRows(6);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
