using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.ProgramaIdioma
{
    public class GetProgramaIdiomaId : IRequest<ProgramaIdiomaDTO>
    {
        public Guid IdProgramaIdioma { get; set; }
    }
}
