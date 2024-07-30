using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetAllIdiomasByEstudianteId : IRequest<List<IdiomaDTO>>
    {
        public Guid IdEstudiante { get; set; }
    }
}
