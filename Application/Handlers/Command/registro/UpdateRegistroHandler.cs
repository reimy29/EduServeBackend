using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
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

            registro.FechaRegistro = request.FechaRegistro ?? registro.FechaRegistro;
            //registro.Estado = request.Estado ?? registro.Estado;
            registro.NotaFinal = request.NotaFinal ?? registro.NotaFinal;
            registro.TotalPrecio = request.TotalPrecio ?? registro.TotalPrecio;
            registro.IdGrupo = request.IdGrupo ?? registro.IdGrupo;
            registro.IdEstudiante = request.IdEstudiante ?? registro.IdEstudiante;
            if (Enum.TryParse(request.Estado, out RegistroEstado estado))
            {
                registro.Estado = estado;
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor de Estado no es válido" });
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
