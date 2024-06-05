using EduServer_Plataform.Application.Services.Queries.DocenteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.docenteMateria
{
    public class PaginationDocenteMateriaHandler : IRequestHandler<PaginacionDocenteMateria, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginationDocenteMateriaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }

        public async Task<PaginacionModel> Handle(PaginacionDocenteMateria request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_DocenteMateria";
            var filtrado = "nombre";
            var parametros = new Dictionary<string, object>
            {
                { "CodDocente", request.CodDocente }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado, cancellationToken);

        }
    }
}
