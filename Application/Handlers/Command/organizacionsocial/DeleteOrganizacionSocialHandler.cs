using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class DeleteOrganizacionSocialHandler : IRequestHandler<DeleteOrganizacionSocial, int>
    {
        private readonly eduserverContext _context;

        public DeleteOrganizacionSocialHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteOrganizacionSocial request, CancellationToken cancellationToken)
        {
            var organizacionsocial = await _context
                    .OrganizacionSocial
                    .FindAsync(request.IdOrganizacionSocial);

            if (organizacionsocial == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la organizacion social seleccionada" });
            }

            _context.Remove(organizacionsocial);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la organizacion social" });
        }
    }
}
