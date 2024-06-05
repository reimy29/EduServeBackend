using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Calificacion
{
    public class GetRegistro : IRequest<List<object>>
    {
        public string CodEstudiante { get; set; }
    }
}
