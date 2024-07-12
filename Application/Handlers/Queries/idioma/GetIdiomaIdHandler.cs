using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetIdiomaIdHandler : IRequestHandler<GetIdiomaId, IdiomaDTO>
    {
        private readonly IIdioma _IIdioma;

        public GetIdiomaIdHandler(IIdioma idioma)
        {
            _IIdioma = idioma;
        }
        public async Task<IdiomaDTO> Handle(GetIdiomaId request, CancellationToken cancellationToken)
        {
            var idioma = await _IIdioma.ObtenerIdiomaId(request.IdIdioma);
            if (idioma == null)
            {
                throw new Exception("No se encontro registro del idioma");
            }

            return idioma;
        }

    }
}
