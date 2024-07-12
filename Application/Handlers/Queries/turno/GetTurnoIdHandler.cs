using EduServer_Plataform.Application.Services.Queries.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.turno
{
    public class GetTurnoIdHandler : IRequestHandler<GetTurnoId, TurnoDTO>
    {
        private readonly ITurno _ITurno;

        public GetTurnoIdHandler(ITurno turno)
        {
            _ITurno = turno;
        }
        public async Task<TurnoDTO> Handle(GetTurnoId request, CancellationToken cancellationToken)
        {
            var turno = await _ITurno.ObtenerTurnoId(request.IdTurno);
            if (turno == null)
            {
                throw new Exception("No se encontro registro del turno");
            }

            return turno;
        }
    }
}
