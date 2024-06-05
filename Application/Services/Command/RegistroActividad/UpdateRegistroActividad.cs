using MediatR;

namespace EduServer_Plataform.Application.Services.Command.MateriaActividad
{
    public class UpdateRegistroActividad : IRequest<int>
    {
        public Guid IdRegistroActividad { get; set; }
        public Guid? IdActividad { get; set; }
        public Guid? IdRegistro { get; set; }
    }
}
