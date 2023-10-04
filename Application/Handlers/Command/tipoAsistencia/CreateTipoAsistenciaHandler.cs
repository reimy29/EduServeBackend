using EduServer_Plataform.Application.Services.Command.Pago;
using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.tipoAsistencia
{
    public class CreateTipoAsistenciaHandler : IRequestHandler<CreateTipoAsistencia,int>
    {

        private readonly ITipo _tiporepository;

        public CreateTipoAsistenciaHandler(ITipo tiporepository)
        {
            _tiporepository = tiporepository;
        }


        public async Task<int> Handle(CreateTipoAsistencia request, CancellationToken cancellationToken)
        {
            var tipo = new TipoDTO
            {
                Descripcion  = request.Descripcion
            };

            var resultado = await _tiporepository.RegisterTipo(tipo);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new Exception("No se pudo registrar el tipo de asistencia");
        }
    }
}
