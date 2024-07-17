using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.ProgramaIdioma
{
    public class UpdateProgramaIdioma : IRequest<ProgramaIdiomaDTO>
    {
        public Guid IdProgramaIdioma { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdIdioma { get; set; }
    }
}
