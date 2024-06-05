using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class CreateAsistenciaEstudianteHandler : IRequestHandler<CreateAsistencia, int>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public CreateAsistenciaEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<int> Handle(CreateAsistencia request, CancellationToken cancellationToken)
        {
            Guid IdAsis = Guid.NewGuid();
            var AsistenciaEstudiante = new AsistenciaEstudianteDTO
            {
                IdAsistencia = IdAsis,
                IdMateria = request.IdMateria,
                IdTipo = request.IdTipo,
                CodDocente = request.CodDocente,
                CodEstudiante = request.CodEstudiante,
                FechaAsistencia = request.FechaAsistencia
            };

            var data = _mapper.Map<AsistenciaEstudiante>(AsistenciaEstudiante);
            _context.AsistenciaEstudiante.Add(data);

            var resultado = await _context.SaveChangesAsync(cancellationToken);

            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha registrado la asistencia, intente nuevamente" });
        }
    }
}
