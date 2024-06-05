using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Actividad
{
    public class GetActividadMateria:IRequest<List<object>>
    {
        public Guid IdMateria { get; set; }
    }
}
