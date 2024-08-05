using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetAllGruposByEstudiante : IRequest<List<GrupoDTO>>
    {
        public Guid IdEstudiante { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
