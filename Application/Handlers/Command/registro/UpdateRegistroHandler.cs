using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class UpdateRegistroHandler : IRequestHandler<UpdateRegistro, int>
    {
        private readonly eduserverContext _context;

        public UpdateRegistroHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateRegistro request, CancellationToken cancellationToken)
        {
            var registro = await _context.Registro.FindAsync(request.IdRegistro);
            if (registro == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de registro seleccionada" });
            }

<<<<<<< HEAD
            /*calificacion.Descripcion = request.Descripcion ?? calificacion.Descripcion;
            calificacion.Inscrito = request.Inscrito ?? calificacion.Inscrito;
            calificacion.Nota = request.Nota ?? calificacion.Nota;
*/
=======
            registro.FechaRegistro = request.FechaRegistro ?? registro.FechaRegistro;
            registro.Estado = request.Estado ?? registro.Estado;
            registro.NotaFinal = request.NotaFinal ?? registro.NotaFinal;
            registro.TotalPrecio = request.TotalPrecio ?? registro.TotalPrecio;
            registro.IdGrupo = request.IdGrupo ?? registro.IdGrupo;
            registro.IdPersona = request.IdPersona ?? registro.IdPersona;

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
