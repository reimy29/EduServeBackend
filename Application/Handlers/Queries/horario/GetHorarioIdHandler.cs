using EduServer_Plataform.Application.Services.Queries.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.horario
{
    public class GetHorarioIdHandler : IRequestHandler<GetHorarioId, HorarioDTO>
    {
        private readonly IHorario _IHorario;

        public GetHorarioIdHandler(IHorario horario)
        {
            _IHorario = horario;
        }
        public async Task<HorarioDTO> Handle(GetHorarioId request, CancellationToken cancellationToken)
        {
            var horario = await _IHorario.ObtenerHorarioId(request.IdHorario);
            if (horario == null)
            {
                throw new Exception("No se encontro registro del horario");
            }

            return horario;
        }
    }
}
