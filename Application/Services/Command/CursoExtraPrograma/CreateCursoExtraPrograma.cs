using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtraPrograma
{
    public class CreateCursoExtraPrograma : IRequest<Guid>
    {
        public Guid IdCursoExtra { get; set; }
        public Guid IdPrograma { get; set; }
    }
}
