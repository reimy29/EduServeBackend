using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Actividad
{
    public class GetActividadMateriaDocente : IRequest<List<object>>
    {
        public Guid IdMateria { get; set; }
        public string CodDoc { get; set; }
    }
}
