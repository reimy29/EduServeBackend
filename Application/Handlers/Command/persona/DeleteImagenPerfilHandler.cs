using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class DeleteImagenPerfilHandler : IRequestHandler<DeleteImagenPerfil, bool>
    {
        private readonly IPersona _persona;

        public DeleteImagenPerfilHandler(IPersona persona)
        {
            _persona = persona;
        }

        public async Task<bool> Handle(DeleteImagenPerfil request, CancellationToken cancellationToken)
        {
            return await _persona.DeleteImagenPerfilAsync(request.IdPersona);
        }
    }
}
