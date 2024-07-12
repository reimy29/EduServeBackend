using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class DeletePaisHandler : IRequestHandler<DeletePais, int>
    {
        private readonly eduserverContext _context;

        public DeletePaisHandler(eduserverContext context) 
        {
            _context = context;
        }

        public async Task<int> Handle(DeletePais request, CancellationToken cancellationToken)
        {
            var pais = await _context
                .Pais
                .FindAsync(request.IdPais);

            if (pais == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el pais seleccionada"});
            }

            _context.Remove(pais);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0) 
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar el dato de pais" });
        }
    }
}
