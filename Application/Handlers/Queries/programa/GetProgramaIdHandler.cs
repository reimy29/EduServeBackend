using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programa
{
    public class GetProgramaIdHandler : IRequestHandler<GetProgramaId, ProgramaDTO>
    {
        private readonly IPrograma _IPrograma;

        public GetProgramaIdHandler(IPrograma programa)
        {
            _IPrograma = programa;
        }
        public async Task<ProgramaDTO> Handle(GetProgramaId request, CancellationToken cancellationToken)
        {
            var programa = await _IPrograma.ObtenerProgramaId(request.IdPrograma);
            if (programa == null)
            {
                throw new Exception("No se encontro registro del programa");
            }

            return programa;
        }

    }
}
