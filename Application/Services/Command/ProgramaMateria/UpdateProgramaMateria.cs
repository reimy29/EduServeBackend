using MediatR;

namespace EduServer_Plataform.Application.Services.Command.ProgramaMateria
{
    public class UpdateProgramaMateria:IRequest<int>
    {
        public Guid? IdPrograma { get; set; }
        public Guid? IdMateria { get; set; }
    }
}
