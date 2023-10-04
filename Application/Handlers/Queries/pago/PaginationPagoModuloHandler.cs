using EduServer_Plataform.Application.Services.Queries.Pago;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pago
{
    public class PaginationPagoModuloHandler : IRequestHandler<PaginationPagoModulo, PaginacionModel>
    {

        private readonly IPaginacion _paginacion;

        public PaginationPagoModuloHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }


        public async Task<PaginacionModel> Handle(PaginationPagoModulo request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_pagoestudiantemodulo";
            var filtrado = "nombreCompleto";
            var parametros = new Dictionary<string, object>
            {
                { "Nombre", request.Nombre }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado, cancellationToken);
        }
    }
}
