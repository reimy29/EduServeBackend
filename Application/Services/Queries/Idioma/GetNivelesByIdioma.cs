using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetNivelesByIdioma : IRequest<List<NivelDTO>>
    {
        public Guid IdIdioma { get; set; }
    }
}
