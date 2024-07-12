using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtra
{
    public class DeleteCursoExtra : IRequest<int>
    {
        public Guid IdCursoExtra { get; set; }
    }
}
