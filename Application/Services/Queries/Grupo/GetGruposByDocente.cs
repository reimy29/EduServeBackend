using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetGruposByDocente : IRequest<List<GrupoDTO>>
    {
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
