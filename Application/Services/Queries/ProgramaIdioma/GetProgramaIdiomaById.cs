using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.ProgramaIdioma
{
    public class GetProgramaIdiomaById : IRequest<ProgramaIdiomaDTO>
    {
        public Guid IdProgramaIdioma { get; set; }
    }
}
