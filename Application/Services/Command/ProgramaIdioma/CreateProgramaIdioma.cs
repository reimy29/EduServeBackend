using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.ProgramaIdioma
{
    public class CreateProgramaIdioma : IRequest<ProgramaIdiomaDTO>
    {
        public Guid? IdPrograma { get; set; }
        public Guid? IdIdioma { get; set; }
    }
}
