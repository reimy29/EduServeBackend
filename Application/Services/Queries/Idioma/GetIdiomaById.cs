using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetIdiomaById : IRequest<IdiomaDTO>
    {
        public Guid IdIdioma { get; set; }
    }
}
