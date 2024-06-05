using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EstudianteMateria
{
    public class DeleteRegistro : IRequest<int>
    {
        public Guid IdRegistro { get; set; }
    }
}
