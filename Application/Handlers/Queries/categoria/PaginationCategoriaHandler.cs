using EduServer_Plataform.Application.Services.Queries.Categoria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.categoria
{
    public class PaginationCategoriaHandler : IRequestHandler<PaginationCategoria, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginationCategoriaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }

        public async Task<PaginacionModel> Handle(PaginationCategoria request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_categoria";
            var ordenar = "nombre";
            var parametros = new Dictionary<string, object>
            {
                { "NombreCategoria", request.NombreCompleto }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, ordenar, cancellationToken);
        }
    }
}
