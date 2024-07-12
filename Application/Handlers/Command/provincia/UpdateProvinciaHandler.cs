using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class UpdateProvinciaHandler : IRequestHandler<UpdateProvincia, int>
    {
        private readonly eduserverContext _context;

        public UpdateProvinciaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateProvincia request, CancellationToken cancellationToken)
        {
            var provincia = await _context.Provincia.FindAsync(request.IdProvincia);

            if (provincia == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro la provincia seleccionada"});
            }

            provincia.NombreProvincia = request.NombreProvincia ?? provincia.NombreProvincia;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
