using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtraPrograma
{
    public class DeleteCursoExtraPrograma : IRequest<int>
    {
        public Guid IdCursoExtraPrograma { get; set; }
    }
}
