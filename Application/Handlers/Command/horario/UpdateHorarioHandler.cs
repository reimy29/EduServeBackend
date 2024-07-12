using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class UpdateHorarioHandler : IRequestHandler<UpdateHorario, int>
    {
        private readonly eduserverContext _context;

        public UpdateHorarioHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateHorario request, CancellationToken cancellationToken)
        {
            var horario = await _context.Horario.FindAsync(request.IdHorario);
            if (horario == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de los horarios seleccionado" });
            }

            horario.HoraInicio = request.HoraInicio ?? horario.HoraInicio;
            horario.HoraFin = request.HoraFin ?? horario.HoraFin;
            horario.NroAula = request.NroAula ?? horario.NroAula;
            horario.IdGrupo = request.IdGrupo ?? horario.IdGrupo;
            horario.IdDia = request.IdDia ?? horario.IdDia;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
