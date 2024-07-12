using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class PaginacionEstudianteHandler : IRequestHandler<PaginacionEstudiante, PaginacionModel>
    {
        private readonly IPaginacion _paginacion;

        public PaginacionEstudianteHandler(IPaginacion paginacion)
        {
            _paginacion = paginacion;
        }


        public async Task<PaginacionModel> Handle(PaginacionEstudiante request, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_paginacion_estudiante";
            var ordenar = "nombreCompleto";
            var parametros = new Dictionary<string, object>
            {
               /* { "NombreEstudiante", request.nombreCompleto }*/
            };

            return await _paginacion.GetPaginacion(storeProcedure, request.NumeroPagina, request.CantidadElemento, parametros, ordenar, cancellationToken);

        }
    }
}
