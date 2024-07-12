using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Programa
{
    public class GetProgramaById : IRequest<ProgramaDTO>
    {
        public Guid IdPrograma { get; set; }
    }
}
