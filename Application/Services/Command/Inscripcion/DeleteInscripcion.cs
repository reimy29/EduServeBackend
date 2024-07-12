using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Inscripcion
{
    public class DeleteInscripcion : IRequest<int>
    {
        public Guid IdInscripcion { get; set; }
    }
}
