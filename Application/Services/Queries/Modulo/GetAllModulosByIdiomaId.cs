using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modulo
{
    public class GetAllModulosByIdiomaId : IRequest<List<ModuloDTO>>
    {
        public Guid IdIdioma { get; set; }
    }
}
