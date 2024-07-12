using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class UpdateProgramaHandler : IRequestHandler<UpdatePrograma, int>
    {
        private readonly eduserverContext _context;

        public UpdateProgramaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdatePrograma request, CancellationToken cancellationToken)
        {
            var programa = await _context.Programa.FindAsync(request.IdPrograma);
            if (programa == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el programa seleccionada" });
            }
<<<<<<< HEAD
=======

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            programa.Nombre = request.Nombre ?? programa.Nombre;
            programa.Duracion = request.Duracion ?? programa.Duracion;
            programa.TotalPrecio = request.TotalPrecio ?? programa.TotalPrecio;
           
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
