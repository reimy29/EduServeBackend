using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Docente
{
    public class GetAllDocentesByIdiomaId : IRequest<List<DocenteDTO>>
    {
        public Guid IdIdioma { get; set; }
    }
}
