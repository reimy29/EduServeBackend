using MediatR;

namespace EduServer_Plataform.Application.Services.Command.ProgramaMateria
{
    public class DeleteProgramaMateria:IRequest<int>
    {
        public Guid IdMateria { get; set; }
    }
}
