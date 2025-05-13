using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public record DeleteImagenPerfil(Guid IdPersona) : IRequest<bool>;
    
}
