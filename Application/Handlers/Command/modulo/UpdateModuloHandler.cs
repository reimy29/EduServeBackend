using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class UpdateModuloHandler : IRequestHandler<UpdateModulo, int>
    {
        private readonly eduserverContext _context;

        public UpdateModuloHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateModulo request, CancellationToken cancellationToken)
        {
            var modulo = await _context.Modulo.FindAsync(request.IdModulo);
            if (modulo == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del modulo seleccionada" });
            }

            modulo.Nombre = request.Nombre ?? modulo.Nombre;         
           /* modulo.Estado = request.Estado ?? modulo.Estado;*/
            modulo.IdIdioma = request.IdIdioma ?? modulo.IdIdioma;
            modulo.IdNivel = request.IdNivel ?? modulo.IdNivel;

            if (Enum.TryParse(request.Estado, out ModuloEstado estado))
            {
                modulo.Estado = estado;
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor de Sexo no es válido" });
            }

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
