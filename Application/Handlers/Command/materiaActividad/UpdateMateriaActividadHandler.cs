using AutoMapper;
using EduServer_Plataform.Application.Services.Command.MateriaActividad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materiaActividad
{
    public class UpdateMateriaActividadHandler : IRequestHandler<UpdateRegistroActividad,int>
    {
        public readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public UpdateMateriaActividadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> Handle(UpdateRegistroActividad request, CancellationToken cancellationToken)
        {
            var materiaactividad = await _context.RegistroActividad.FindAsync(request.IdRegistroActividad);
            if (materiaactividad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "actividad no encontrada" });
            }


            materiaactividad.IdActividad = request.IdActividad ?? materiaactividad.IdActividad;
            materiaactividad.IdRegistro = request.IdRegistro ?? materiaactividad.IdRegistro;

            var response = await _context.SaveChangesAsync(cancellationToken);

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha actualizado la actividad con la materia, intente nuevamente" });
        }
    }
}
