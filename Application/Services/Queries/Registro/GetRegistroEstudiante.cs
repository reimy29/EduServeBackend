using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetRegistroEstudiante : IRequest<List<object>>
    {
        public Guid idMateria { get; set; }
    }
}
