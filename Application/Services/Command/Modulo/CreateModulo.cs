using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class CreateModulo : IRequest<Guid>
    {
        public string Nombre { get; set; }
<<<<<<< HEAD
        public string Estado { get; set; } //estado es compatible con string y ENUM
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }
=======
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
