using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class UpdateCursoExtraHandler : IRequestHandler<UpdateCursoExtra, int>
    {
        private readonly eduserverContext _context;

        public UpdateCursoExtraHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateCursoExtra request, CancellationToken cancellationToken)
        {
            var cursoextra = await _context.CursoExtra.FindAsync(request.IdCursoExtra);
            if (cursoextra == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de curso extra seleccionada" });
            }

            cursoextra.Nombre = request.Nombre ?? cursoextra.Nombre;
            cursoextra.HoraInicio = request.HoraInicio ?? cursoextra.HoraInicio;
            cursoextra.HoraFin = request.HoraFin ?? cursoextra.HoraFin;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
