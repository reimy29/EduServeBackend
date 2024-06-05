using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.Docente
{
    public class PaginationDocenteHandler : IRequestHandler<PaginationDocente, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginationDocenteHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }

        public async Task<PaginacionModel> Handle(PaginationDocente request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_docente";
            var ordenar = "nombreCompleto";
            var parametros = new Dictionary<string, object>
            {
                { "NombreDocente", request.nombreCompleto }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, ordenar, cancellationToken);
        }
    }
}
