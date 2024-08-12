using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetAllEstudiantesByPrograma : IRequest<List<EstudianteDTO>>
    {
        public Guid IdPrograma { get; set; }
    }
}
