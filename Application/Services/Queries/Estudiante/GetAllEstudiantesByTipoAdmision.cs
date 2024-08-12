using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetAllEstudiantesByTipoAdmision : IRequest<List<EstudianteDTO>>
    {
        public Guid IdTipoAdmision { get; set; }
    }
}
