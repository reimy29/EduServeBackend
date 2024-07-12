using EduServer_Plataform.Application.Services.Queries.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programaidioma
{
    public class GetProgramaIdiomaIdHandler : IRequestHandler<GetProgramaIdiomaId, ProgramaIdiomaDTO>
    {
        private readonly IProgramaIdioma _IProgramaIdioma;

        public GetProgramaIdiomaIdHandler(IProgramaIdioma programaidioma)
        {
            _IProgramaIdioma = programaidioma;
        }
        public async Task<ProgramaIdiomaDTO> Handle(GetProgramaIdiomaId request, CancellationToken cancellationToken)
        {
            var programaidioma = await _IProgramaIdioma.ObtenerProgramaIdiomaId(request.IdProgramaIdioma);
            if (programaidioma == null)
            {
                throw new Exception("No se encontro registro del programa idioma");
            }

            return programaidioma;
        }
    }
}
