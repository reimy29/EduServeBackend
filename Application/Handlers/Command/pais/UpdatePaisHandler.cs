using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;


namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class UpdatePaisHandler : IRequestHandler<UpdatePais, int>
    {
        private readonly eduserverContext _context;

        public UpdatePaisHandler(eduserverContext context) 
        {
            _context = context;
        }

        public async Task<int> Handle(UpdatePais request, CancellationToken cancellationToken)
        {
            var pais = await _context.Pais.FindAsync(request.IdPais);

            if (pais == null) 
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el pais seleccionada" });
            }

            pais.NombrePais = request.NombrePais ?? pais.NombrePais;

            var response = await _context.SaveChangesAsync();

            if (response > 0) 
            {
                return response;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
