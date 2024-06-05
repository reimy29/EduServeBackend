using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class DeletePersonaHandler : IRequestHandler<DeletePersona, int>
    {
        private readonly eduserverContext _context;

        public DeletePersonaHandler(eduserverContext context)
        {
            _context = context;
        }


        public async Task<int> Handle(DeletePersona request, CancellationToken cancellationToken)
        {
            var persona = await _context
                    .Persona
                    .FindAsync(request.IdPersona);

            if (persona == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro la persona seleccionada" });
            }

            _context.Remove(persona);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la persona" });
        }
    }
}
