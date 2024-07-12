using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.CursoExtraPrograma
{
    public class GetCursoExtraProgramaId : IRequest<CursoExtraProgramaDTO>
    {
        public Guid IdCursoExtraPrograma { get; set; }
    }
}
