using MediatR;

namespace EduServer_Plataform.Application.Services.Command.MateriaActividad
{
    public class CreateRegistroActividad : IRequest<int>
    {
        public Guid IdActividad { get; set; }
        public Guid IdRegistro { get; set; }
    }
}
