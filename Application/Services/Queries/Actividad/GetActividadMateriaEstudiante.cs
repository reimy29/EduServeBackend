using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Actividad
{
    public class GetActividadMateriaEstudiante : IRequest<List<object>>
    {
        public Guid IdMateria { get; set; }
        public string CodEstudiante { get; set; }
    }
}
