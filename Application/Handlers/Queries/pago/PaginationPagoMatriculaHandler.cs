using EduServer_Plataform.Application.Services.Queries;
using EduServer_Plataform.Application.Services.Queries.Pago;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pago
{
    public class PaginationPagoMatriculaHandler : IRequestHandler<PaginationPagoMatricula, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginationPagoMatriculaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }


        public async Task<PaginacionModel> Handle(PaginationPagoMatricula request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_pagoestudiantematricula";
            var filtrado = "nombreCompleto";
            var parametros = new Dictionary<string, object>
            {
                { "Nombre", request.Nombre }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado, cancellationToken);
        }
    }
}
