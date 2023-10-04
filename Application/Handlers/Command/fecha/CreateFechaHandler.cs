using EduServer_Plataform.Application.Services.Command.Fecha;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Fecha;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.fecha
{
    public class CreateFechaHandler : IRequestHandler<CreateFecha, int>
    {
        private readonly IFecha _fecharepository;

        public CreateFechaHandler(IFecha fecharepository)
        {
            _fecharepository = fecharepository;
        }

        public async Task<int> Handle(CreateFecha request, CancellationToken cancellationToken)
        {
            var fecha = new FechaDTO
            {
                Modulo = request.Modulo,
                Semestre = request.Semestre,
                Anio = request.Anio
            };

            var resultado = await _fecharepository.RegisterFecha(fecha);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se logro guardar la fecha"});

        }
    }
}
