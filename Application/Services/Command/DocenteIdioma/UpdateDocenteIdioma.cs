using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class UpdateDocenteIdioma : IRequest<int>
    {
        public Guid IdDocenteIdioma { get; set; }
<<<<<<< HEAD
        public Guid? IdDocente { get; set; }
=======
        public Guid? IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid? IdIdioma { get; set; }
    }
}
