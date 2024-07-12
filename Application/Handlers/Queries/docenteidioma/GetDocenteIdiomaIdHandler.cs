using EduServer_Plataform.Application.Services.Queries.DocenteIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.docenteidioma
{
    public class GetDocenteIdiomaIdHandler : IRequestHandler<GetDocenteIdiomaId, DocenteIdiomaDTO>
    {
        private readonly IDocenteIdioma _IDocenteIdioma;

        public GetDocenteIdiomaIdHandler(IDocenteIdioma docenteidioma)
        {
            _IDocenteIdioma = docenteidioma;
        }
        public async Task<DocenteIdiomaDTO> Handle(GetDocenteIdiomaId request, CancellationToken cancellationToken)
        {
            var docenteidioma = await _IDocenteIdioma.ObtenerDocenteIdiomaId(request.IdDocenteIdioma);
            if (docenteidioma == null)
            {
                throw new Exception("No se encontro registro del docente idioma");
            }

            return docenteidioma;
        }
    }
}
