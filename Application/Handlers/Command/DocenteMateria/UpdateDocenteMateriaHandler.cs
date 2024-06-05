using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteMateria
{
    public class UpdateDocenteMateriaHandler : IRequestHandler<UpdateDocenteMateria,int>
    {
        private readonly eduserverContext _context;

        public UpdateDocenteMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateDocenteMateria request, CancellationToken cancellationToken)
        {
            var registroDocenteMateria = await _context.DocenteMateria.FindAsync(request.IdDocenteMateria);
            if (registroDocenteMateria == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion sobre esta asignacion del docente a la materia" });
            }

            registroDocenteMateria.CodDocente = request.CodDocente ?? registroDocenteMateria.CodDocente;
            registroDocenteMateria.CuentaZoom = request.CuentaZoom ?? registroDocenteMateria.CuentaZoom;
            registroDocenteMateria.Contraseña = request.Contraseña ?? registroDocenteMateria.Contraseña;
            registroDocenteMateria.HoraInicio = request.HoraInicio ?? registroDocenteMateria.HoraInicio;
            registroDocenteMateria.HoraFin = request.HoraFin ?? registroDocenteMateria.HoraFin;
            registroDocenteMateria.IdGrupo = request.IdGrupo ?? registroDocenteMateria.IdGrupo;
            registroDocenteMateria.IdMateria = request.IdMateria ?? registroDocenteMateria.IdMateria;
            registroDocenteMateria.IdPersonalApoyo = request.IdPersonalApoyo ?? registroDocenteMateria.IdPersonalApoyo;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.FailedDependency, new { message = "La solicitud es invalida debido a un error inesperado" });
        }
    }
}
