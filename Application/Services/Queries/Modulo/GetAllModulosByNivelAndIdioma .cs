using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modulo
{
    public class GetAllModulosByNivelAndIdioma : IRequest<List<ModuloDTO>>
    {
        public Guid IdNivel { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
