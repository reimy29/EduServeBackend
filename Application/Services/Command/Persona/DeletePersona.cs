using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class DeletePersona : IRequest<int>
    {
        public Guid IdPersona { get; set; }
    }
}
