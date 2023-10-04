using EduServer_Plataform.Application.Services.Queries.DocenteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.DocenteMateria
{
    public class PaginacionMateriaHandler : IRequestHandler<PaginationDocenteMateria, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginacionMateriaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }


        public async Task<PaginacionModel> Handle(PaginationDocenteMateria request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_DocenteMateria";
            var filtrado = "nombre";
            var parametros = new Dictionary<string, object>
            {
                { "NombreMateria", request.nombreMateria }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado,cancellationToken);

        }
    }
}
