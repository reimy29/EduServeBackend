using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.DocenteIdioma
{
    public class GetDocenteIdiomaId : IRequest<DocenteIdiomaDTO>
    {
        public Guid IdDocenteIdioma { get; set; }
    }
}
