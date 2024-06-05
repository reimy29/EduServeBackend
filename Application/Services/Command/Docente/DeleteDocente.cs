using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class DeleteDocente : IRequest<int>
    {
        public string CodDocente { get; set; }
    }
}
