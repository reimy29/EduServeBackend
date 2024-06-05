using MediatR;

namespace EduServer_Plataform.Application.Services.Command.MateriaActividad
{
    public class DeleteRegistroActividad : IRequest<int>
    {
        public Guid IdRegistroActividad { get; set; }
    }
}
