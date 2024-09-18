using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetAllGruposByNivelModuloIdioma : IRequest<List<GrupoDTO>>
    {
        public Guid IdNivel { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdTurno { get; set; }
    }
}
