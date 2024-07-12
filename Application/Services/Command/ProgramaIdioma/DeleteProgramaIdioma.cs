using MediatR;

namespace EduServer_Plataform.Application.Services.Command.ProgramaIdioma
{
    public class DeleteProgramaIdioma : IRequest<int>
    {
        public Guid IdProgramaIdioma { get; set; }
    }
}
