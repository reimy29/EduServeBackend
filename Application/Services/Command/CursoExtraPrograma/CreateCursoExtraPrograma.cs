using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtraPrograma
{
    public class CreateCursoExtraPrograma : IRequest<CursoExtraProgramaDTO>
    {
        public Guid IdCursoExtra { get; set; }
        public Guid IdPrograma { get; set; }
    }
}
