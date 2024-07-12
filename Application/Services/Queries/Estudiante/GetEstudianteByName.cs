using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetEstudianteByName : IRequest<List<EstudianteDTO>>
    {
        public string? NombreCompleto { get; set; }
    }
}
