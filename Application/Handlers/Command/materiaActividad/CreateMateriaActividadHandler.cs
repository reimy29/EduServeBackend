using AutoMapper;
using EduServer_Plataform.Application.Services.Command.MateriaActividad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materiaActividad
{
    public class CreateMateriaActividadHandler : IRequestHandler<CreateRegistroActividad, int>
    {

        public readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public CreateMateriaActividadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateRegistroActividad request, CancellationToken cancellationToken)
        {
            Guid IdRegAct = Guid.NewGuid();
            var AsistenciaEstudiante = new RegistroActividadDTO
            {
                IdRegistroActividad = IdRegAct,
                IdActividad = request.IdActividad,
                IdRegistro = request.IdRegistro
            };

            var data = _mapper.Map<RegistroActividad>(AsistenciaEstudiante);
            _context.RegistroActividad.Add(data);

            var resultado = await _context.SaveChangesAsync(cancellationToken);

            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha registrado la actividad con la materia, intente nuevamente" });
        }
    }
}
