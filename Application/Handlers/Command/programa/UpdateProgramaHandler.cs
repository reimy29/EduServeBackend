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
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "El programa no existe" });
            }

            programa.IdCategoria = request.IdCategoria ?? programa.IdCategoria;
            programa.IdMateria = request.IdMateria ?? programa.IdMateria;
            programa.Nombre = request.Nombre ?? programa.Nombre;
            programa.Duracion = request.Duracion?? programa.Duracion;


            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado el programa seleccionado" });
        }
    }
}
