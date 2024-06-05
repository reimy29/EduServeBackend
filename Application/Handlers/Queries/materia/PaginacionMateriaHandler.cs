using EduServer_Plataform.Application.Services.Queries.Materia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.materia
{
    public class PaginacionMateriaHandler : IRequestHandler<PaginacionMateria, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginacionMateriaHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }


        public async Task<PaginacionModel> Handle(PaginacionMateria request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_materia";
            var filtrado = "nombre";
            var parametros = new Dictionary<string, object>
            {
                { "NombreMateria", request.Nombre }
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, filtrado, cancellationToken);

        }
    }
}
