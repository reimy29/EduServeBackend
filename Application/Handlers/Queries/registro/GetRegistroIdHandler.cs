using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetRegistroIdHandler : IRequestHandler<GetRegistroId, RegistroDTO>
    {
        private readonly IRegistro _IRegistro;

        public GetRegistroIdHandler(IRegistro registro)
        {
            _IRegistro = registro;
        }
        public async Task<RegistroDTO> Handle(GetRegistroId request, CancellationToken cancellationToken)
        {
            var registro = await _IRegistro.ObtenerRegistroId(request.IdRegistro);
            if (registro == null)
            {
                throw new Exception("No se encontro el registro");
            }

            return registro;
        }
    }
}
