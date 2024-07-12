using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetModuloIdHandler : IRequestHandler<GetModuloId, ModuloDTO>
    {
        private readonly IModulo _IModulo;

        public GetModuloIdHandler(IModulo modulo)
        {
            _IModulo = modulo;
        }
        public async Task<ModuloDTO> Handle(GetModuloId request, CancellationToken cancellationToken)
        {
            var modulo = await _IModulo.ObtenerModuloId(request.IdModulo);
            if (modulo == null)
            {
                throw new Exception("No se encontro registro del modulo");
            }

            return modulo;
        }

    }
}
