using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Registro
{
    public class GetAllRegistrosByFilters : IRequest<List<RegistroDTO>>
    {
        public Guid IdGrupo { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdDocente { get; set; }
    }
}
