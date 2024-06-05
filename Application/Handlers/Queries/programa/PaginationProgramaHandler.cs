using EduServer_Plataform.Application.Services.Queries;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programa
{
    public class PaginationProgramaHandler : IRequestHandler<PaginationGeneric, PaginacionModel>
    {

        private readonly IPaginacion _paginacion;

        public PaginationProgramaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }

        public async Task<PaginacionModel> Handle(PaginationGeneric request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_programa_categoria";
            var filtrado = "nombre";
            var parametros = new Dictionary<string, object>
            {
                { "Nombre", request.Nombre }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado, cancellationToken);
        }
    }
}
