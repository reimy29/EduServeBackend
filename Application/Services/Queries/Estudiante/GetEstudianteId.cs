using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetEstudianteId : IRequest<EstudianteDTO>
    {
        public Guid IdEstudiante { get; set; }
    }
}
