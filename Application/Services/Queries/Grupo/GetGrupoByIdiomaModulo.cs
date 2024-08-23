using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetGrupoByIdiomaModulo : IRequest<List<GrupoDTO>>
    {
        public Guid IdIdioma { get; set; }
        public Guid IdModulo { get; set; }
    }
}
