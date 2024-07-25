using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Programa
{
    public class GetAllProgramasByIdiomaId : IRequest<List<ProgramaDTO>>
    {
        public Guid IdIdioma { get; set; }
    }
}
