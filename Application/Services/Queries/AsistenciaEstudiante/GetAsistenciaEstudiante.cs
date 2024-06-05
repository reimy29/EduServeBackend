using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.AsistenciaEstudiante
{
    public class GetAsistenciaEstudiante:IRequest<List<object>>
    {
        public Guid IdMateria { get; set; }
        public string CodDocente { get; set; }
    }
}
