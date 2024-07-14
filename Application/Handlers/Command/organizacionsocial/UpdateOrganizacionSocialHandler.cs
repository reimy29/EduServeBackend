using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class UpdateOrganizacionSocialHandler : IRequestHandler<UpdateOrganizacionSocial, int>
    {
        private readonly eduserverContext _context;

        public UpdateOrganizacionSocialHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateOrganizacionSocial request, CancellationToken cancellationToken)
        {
            var organizacionsocial = await _context.OrganizacionSocial.FindAsync(request.IdOrganizacionSocial);
            if (organizacionsocial == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la organizacion social seleccionada" });
            }

            organizacionsocial.Nombre = request.Nombre ?? organizacionsocial.Nombre;
            organizacionsocial.Descripcion = request.Descripcion ?? organizacionsocial.Descripcion;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
