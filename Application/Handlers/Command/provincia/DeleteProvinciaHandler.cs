using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class DeleteProvinciaHandler : IRequestHandler<DeleteProvincia, int>
    {
        private readonly eduserverContext _context;

        public DeleteProvinciaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteProvincia request, CancellationToken cancellationToken)
        {
            var provincia = await _context
                .Provincia
                .FindAsync(request.IdProvincia);

            if (provincia == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro la provincia seleccionada"});
            }

            _context.Remove(provincia);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar el dato de la provincia" });
        }
    }
}
