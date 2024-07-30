using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetAllIdiomasByDocenteId : IRequest<List<IdiomaDTO>>
    {
        public Guid IdDocente { get; set; }
    }
}
