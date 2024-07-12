using EduServer_Plataform.Application.Services.Queries.Dia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.dia
{
    public class GetDiaIdHandler : IRequestHandler<GetDiaId, DiaDTO>
    {
        private readonly IDia _IDia;

        public GetDiaIdHandler(IDia dia)
        {
            _IDia = dia;
        }
        public async Task<DiaDTO> Handle(GetDiaId request, CancellationToken cancellationToken)
        {
            var dia = await _IDia.ObtenerDiaId(request.IdDia);
            if (dia == null)
            {
                throw new Exception("No se encontro registro del dia");
            }

            return dia;
        }
    }
}
