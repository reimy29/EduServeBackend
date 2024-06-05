using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class CreatePrograma : IRequest<Guid>
    {
        public List<ProgramaModel> listPrograma { get; set; }
    }
}
