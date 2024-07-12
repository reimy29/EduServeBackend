using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class CreateDocenteIdioma : IRequest<Guid>
    {
        public Guid IdPersona { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
