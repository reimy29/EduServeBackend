using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetEstudianteByName : IRequest<List<object>>
    {
        public string? nombreCompleto { get; set; }
    }
}
