using ClosedXML.Excel;
using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class GetGrupoUserNameExportADMHandler : IRequestHandler<GetGrupoUserNameExportADM, byte[]>
    {
        private readonly eduserverContext _context;
        public GetGrupoUserNameExportADMHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<byte[]> Handle(GetGrupoUserNameExportADM request, CancellationToken cancellationToken)
        {
            var grupo = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.Registro)
                    .ThenInclude(r => r.IdEstudianteNavigation)
                        .ThenInclude(e => e.IdPersonaNavigation)
                            .ThenInclude(p => p.IdUserNavigation) // Asegúrate que tengas esta relación
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation)
                        .ThenInclude(h => h.IdDiaNavigation)
                .FirstOrDefaultAsync(g => g.IdGrupo == request.IdGrupo, cancellationToken);

            if (grupo == null)
                throw new Exception("Grupo no encontrado");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Estudiantes");

            // ==== Estilos ====
            var infoStyle = workbook.Style;
            infoStyle.Font.Bold = true;

            var headerStyle = workbook.Style;
            headerStyle.Font.Bold = true;
            headerStyle.Fill.BackgroundColor = XLColor.LightGray;
            headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerStyle.Border.InsideBorder = XLBorderStyleValues.Thin;

            var cellStyle = workbook.Style;
            cellStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cellStyle.Border.InsideBorder = XLBorderStyleValues.Thin;
            cellStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

            // ==== Información del grupo ====
            var docente = grupo.IdDocenteNavigation?.IdPersonaNavigation;
            worksheet.Cell("A1").Value = "Docente:";
            worksheet.Cell("B1").Value = docente != null
                ? $"{docente.Nombre} {docente.Apellido}"
                : "Sin asignar";
            worksheet.Cell("B1").Style = infoStyle;

            worksheet.Cell("D1").Value = "Grupo:";
            worksheet.Cell("E1").Value = grupo.Nombre;
            worksheet.Range("E1:G1").Merge();
            worksheet.Cell("E1").Style = infoStyle;

            worksheet.Cell("A2").Value = "Celular:";
            worksheet.Cell("B2").Value = docente?.Celular ?? "No disponible";
            worksheet.Cell("B2").Style = infoStyle;

            // ==== Horario del grupo ====
            if (grupo.HorarioGrupo != null && grupo.HorarioGrupo.Any())
            {
                worksheet.Cell("D2").Value = "Horario:";
                worksheet.Cell("E2").Value = string.Join(", ", grupo.HorarioGrupo.Select(hg =>
                    $"{hg.IdHorarioNavigation?.IdDiaNavigation?.Nombre} " +
                    $"{hg.IdHorarioNavigation?.HoraInicio:hh\\:mm}-" +
                    $"{hg.IdHorarioNavigation?.HoraFin:hh\\:mm}" +
                    $"{(hg.NroAula.HasValue ? $" (Aula {hg.NroAula})" : "")}"));
                worksheet.Range("E2:G2").Merge();
                worksheet.Cell("E2").Style = infoStyle;
            }

            // ==== Encabezados de tabla ====
            worksheet.Cell("A4").Value = "ESTUDIANTE";
            worksheet.Cell("B4").Value = "USERNAME";
            worksheet.Range("A4:B4").Style = headerStyle;

            // ==== Datos ====
            int row = 5;
            foreach (var registro in grupo.Registro.OrderBy(r => r.IdEstudianteNavigation.IdPersonaNavigation.Nombre))
            {
                var persona = registro.IdEstudianteNavigation.IdPersonaNavigation;
                var username = persona.IdUserNavigation?.UserName ?? "Sin usuario";

                worksheet.Cell(row, 1).Value = $"{persona.Nombre} {persona.Apellido}";
                worksheet.Cell(row, 2).Value = username;

                worksheet.Cell(row, 1).Style = cellStyle;
                worksheet.Cell(row, 2).Style = cellStyle;

                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
