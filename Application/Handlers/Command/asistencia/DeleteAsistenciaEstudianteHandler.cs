using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class DeleteAsistenciaEstudianteHandler : IRequestHandler<DeleteAsistencia, int>
    {

        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public DeleteAsistenciaEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> Handle(DeleteAsistencia request, CancellationToken cancellationToken)
        {
            var asistencia = await _context.AsistenciaEstudiante.FindAsync(request.IdAsistencia);

            if (asistencia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion sobre la asistencia" });
            }

            _context.Remove(asistencia);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "ha ocurrido un error al eliminar los datos de la asistencia del estudiante, intente nuevamente" });
        }
    }
}
