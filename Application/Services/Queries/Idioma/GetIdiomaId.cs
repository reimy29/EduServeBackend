using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetIdiomaId : IRequest<IdiomaDTO>
    {
        public Guid IdIdioma { get; set; }
    }
}
