using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using System.Collections.Generic;
namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public record RegistrarEstudiantesMasivosCommand(
        List<EstudianteExcelDTO> Estudiantes
        ) : IRequest<List<EstudianteDTO>>;

}
