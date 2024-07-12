using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class CreateModulo : IRequest<Guid>
    {
        public string Nombre { get; set; }
        public string Estado { get; set; } //estado es compatible con string y ENUM
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }
    }
}
