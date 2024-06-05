using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class UpdateAsistenciaEstudianteHandler : IRequestHandler<UpdateAsistencia, int>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public UpdateAsistenciaEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<int> Handle(UpdateAsistencia request, CancellationToken cancellationToken)
        {
            var asistencia = await _context.AsistenciaEstudiante.FindAsync(request.IdAsistencia);
            if (asistencia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "Asistencia no encontrada" });
            }


            asistencia.IdMateria  = request.IdMateria?? asistencia.IdMateria;
            asistencia.IdTipo = request.IdTipo?? asistencia.IdTipo;
            asistencia.CodDocente = request.CodDocente?? asistencia.CodDocente;
            asistencia.CodEstudiante = request.CodEstudiante ?? asistencia.CodEstudiante;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La solicitud es invalida debido a un error inesperado" });
        }
    }
}
